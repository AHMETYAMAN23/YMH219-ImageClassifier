using ImageClassifier.Models;

namespace ImageClassifier.Services;

/// <summary>
/// Özellik çıkarıcı ile sınıflandırıcı modeli birleştirerek tek görüntü
/// veya bir klasördeki tüm görüntüler için tahmin üretir.
/// </summary>
public sealed class ImagePredictor
{
    private readonly ImageFeaturizer _featurizer;
    private readonly ClassifierModel _model;

    public ImagePredictor(ImageFeaturizer featurizer, ClassifierModel model)
    {
        if (model.FeatureCount != featurizer.FeatureCount)
        {
            throw new ClassifierException(
                $"Model {model.FeatureCount} özellikle eğitilmiş; bu uygulama {featurizer.FeatureCount} özellik üretiyor. Model uyumlu değil.");
        }

        _featurizer = featurizer;
        _model = model;
    }

    public ClassifierModel Model => _model;

    /// <summary>
    /// Tek bir görüntüyü sınıflandırır. Hata durumunda <see cref="ClassifierException"/> fırlatır.
    /// </summary>
    public PredictionResult Predict(string imagePath, string? expectedLabel = null)
    {
        float[] features = _featurizer.Extract(imagePath);
        return PredictionResult.Success(imagePath, _model.Score(features), expectedLabel);
    }

    /// <summary>
    /// Klasördeki desteklenen tüm görüntü dosyalarını listeler.
    /// </summary>
    public static IReadOnlyList<string> FindImages(string folder, bool includeSubfolders)
    {
        if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
        {
            throw new ClassifierException($"Klasör bulunamadı: {folder}");
        }

        try
        {
            SearchOption option = includeSubfolders ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
            return Directory.EnumerateFiles(folder, "*", option)
                .Where(ImageFeaturizer.IsSupportedImage)
                .OrderBy(f => f, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new ClassifierException("Klasör okunamadı: " + ex.Message, ex);
        }
    }

    /// <summary>
    /// Verilen dosyaları sırayla sınıflandırır. Okunamayan dosya işlemi durdurmaz;
    /// o dosya için hata içeren bir sonuç üretilir. Her sonuç <paramref name="progress"/> ile bildirilir.
    /// </summary>
    public IReadOnlyList<PredictionResult> PredictMany(
        IReadOnlyList<string> files,
        IProgress<PredictionResult>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var results = new List<PredictionResult>(files.Count);
        foreach (string file in files)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                break;
            }

            string? expected = FindExpectedLabel(file);
            PredictionResult result;
            try
            {
                result = Predict(file, expected);
            }
            catch (ClassifierException ex)
            {
                result = PredictionResult.Failure(file, ex.Message, expected);
            }

            results.Add(result);
            progress?.Report(result);
        }

        return results;
    }

    /// <summary>
    /// Dosyanın bulunduğu klasörün adı modeldeki bir kategoriyle aynıysa onu "beklenen etiket" kabul eder.
    /// Böylece etiketli bir test klasörü verildiğinde doğruluk da hesaplanabilir.
    /// </summary>
    private string? FindExpectedLabel(string file)
    {
        string? parent = Path.GetFileName(Path.GetDirectoryName(file));
        return parent is null
            ? null
            : _model.Labels.FirstOrDefault(l => string.Equals(l, parent, StringComparison.OrdinalIgnoreCase));
    }
}
