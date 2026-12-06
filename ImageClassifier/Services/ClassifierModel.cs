using System.Text.Json;
using ImageClassifier.Models;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace ImageClassifier.Services;

/// <summary>
/// Eğitilmiş sınıflandırıcıyı (ML.NET modeli) sarmalar: dosyadan yükleme, dosyaya kaydetme
/// ve bir özellik vektörü için tüm kategorilerin olasılıklarını hesaplama.
/// </summary>
public sealed class ClassifierModel : IDisposable
{
    public const string LabelKeyColumn = "LabelKey";

    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    private readonly object _sync = new();
    private readonly MLContext _mlContext;
    private readonly ITransformer _transformer;
    private readonly DataViewSchema _inputSchema;
    private readonly PredictionEngine<LabeledFeatures, ClassPrediction> _engine;

    internal ClassifierModel(MLContext mlContext, ITransformer transformer, DataViewSchema inputSchema, ModelInfo? info, string? filePath)
    {
        _mlContext = mlContext;
        _transformer = transformer;
        _inputSchema = inputSchema;
        FilePath = filePath;

        FeatureCount = inputSchema.GetColumnOrNull(nameof(LabeledFeatures.Features))?.Type is VectorDataViewType vector
            ? vector.Size
            : 0;
        if (FeatureCount <= 0)
        {
            throw new ClassifierException("Model dosyası bu uygulamayla uyumlu değil (özellik sütunu bulunamadı).");
        }

        _engine = mlContext.Model.CreatePredictionEngine<LabeledFeatures, ClassPrediction>(
            transformer,
            inputSchemaDefinition: CreateSchemaDefinition(FeatureCount));

        Labels = ReadLabels(_engine.OutputSchema, info);
        Info = info ?? new ModelInfo { Labels = Labels.ToList() };
    }

    /// <summary>Kategori adları, modelin skor sırasıyla.</summary>
    public IReadOnlyList<string> Labels { get; }

    public ModelInfo Info { get; }

    public int FeatureCount { get; }

    /// <summary>Modelin yüklendiği / kaydedildiği dosya (henüz kaydedilmediyse null).</summary>
    public string? FilePath { get; private set; }

    public static string GetInfoPath(string modelPath) => Path.ChangeExtension(modelPath, ".json");

    /// <summary>
    /// Sabit uzunluklu özellik vektörü içeren giriş şeması.
    /// </summary>
    public static SchemaDefinition CreateSchemaDefinition(int featureCount)
    {
        SchemaDefinition definition = SchemaDefinition.Create(typeof(LabeledFeatures));
        definition[nameof(LabeledFeatures.Features)].ColumnType =
            new VectorDataViewType(NumberDataViewType.Single, featureCount);
        return definition;
    }

    public static ClassifierModel Load(MLContext mlContext, string modelPath)
    {
        if (string.IsNullOrWhiteSpace(modelPath) || !File.Exists(modelPath))
        {
            throw new ClassifierException($"Model dosyası bulunamadı: {modelPath}");
        }

        ITransformer transformer;
        DataViewSchema inputSchema;
        try
        {
            using FileStream stream = File.OpenRead(modelPath);
            transformer = mlContext.Model.Load(stream, out inputSchema);
        }
        catch (Exception ex)
        {
            throw new ClassifierException(
                "Model dosyası açılamadı. Dosya bozuk olabilir veya bir ML.NET modeli değildir.\n\nAyrıntı: " + ex.Message, ex);
        }

        return new ClassifierModel(mlContext, transformer, inputSchema, TryReadInfo(modelPath), modelPath);
    }

    public void Save(string modelPath)
    {
        try
        {
            string? directory = Path.GetDirectoryName(Path.GetFullPath(modelPath));
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            using (FileStream stream = File.Create(modelPath))
            {
                _mlContext.Model.Save(_transformer, _inputSchema, stream);
            }

            File.WriteAllText(GetInfoPath(modelPath), JsonSerializer.Serialize(Info, JsonOptions));
            FilePath = modelPath;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            throw new ClassifierException("Model kaydedilemedi: " + ex.Message, ex);
        }
    }

    /// <summary>
    /// Verilen özellik vektörü için her kategorinin olasılığını (model sırasıyla) döndürür.
    /// </summary>
    public IReadOnlyList<CategoryScore> Score(float[] features)
    {
        if (features.Length != FeatureCount)
        {
            throw new ClassifierException(
                $"Model {FeatureCount} özellik bekliyor ancak {features.Length} özellik verildi. Model bu uygulamayla eğitilmemiş olabilir.");
        }

        ClassPrediction prediction;
        lock (_sync)
        {
            prediction = _engine.Predict(new LabeledFeatures { Features = features });
        }

        var scores = new List<CategoryScore>(Labels.Count);
        for (int i = 0; i < Labels.Count; i++)
        {
            float probability = i < prediction.Score.Length ? prediction.Score[i] : 0f;
            scores.Add(new CategoryScore(Labels[i], probability));
        }

        return scores;
    }

    public void Dispose()
    {
        _engine.Dispose();
        (_transformer as IDisposable)?.Dispose();
    }

    private static ModelInfo? TryReadInfo(string modelPath)
    {
        string infoPath = GetInfoPath(modelPath);
        if (!File.Exists(infoPath))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<ModelInfo>(File.ReadAllText(infoPath));
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            // Bilgi dosyası isteğe bağlıdır; okunamazsa model yine de kullanılabilir.
            return null;
        }
    }

    /// <summary>
    /// Skor sütununun hangi sırayla hangi etikete karşılık geldiğini modelin kendisinden okur.
    /// </summary>
    private static IReadOnlyList<string> ReadLabels(DataViewSchema outputSchema, ModelInfo? info)
    {
        DataViewSchema.Column? scoreColumn = outputSchema.GetColumnOrNull(nameof(ClassPrediction.Score));
        if (scoreColumn is { } column && column.HasSlotNames())
        {
            VBuffer<ReadOnlyMemory<char>> slotNames = default;
            column.GetSlotNames(ref slotNames);
            List<string> labels = slotNames.DenseValues().Select(v => v.ToString()).ToList();
            if (labels.Count > 0)
            {
                return labels;
            }
        }

        if (info is { Labels.Count: > 0 })
        {
            return info.Labels;
        }

        throw new ClassifierException("Model dosyasından kategori adları okunamadı.");
    }
}
