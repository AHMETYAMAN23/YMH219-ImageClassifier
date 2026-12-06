using ImageClassifier.Models;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace ImageClassifier.Services;

/// <summary>
/// Görüntüyü, önceden eğitilmiş ResNet18 ağı (ONNX) ile sayısal özellik vektörüne çevirir.
/// Akış: görüntüyü 224x224'e getir → pikselleri çıkar → ResNet18 özellikleri.
/// Bu sınıf eğitilmez; hem eğitimde hem tahminde aynı şekilde kullanılır (transfer öğrenme).
/// </summary>
public sealed class ImageFeaturizer : IDisposable
{
    public const int ImageSize = 224;
    public const string Description = "ResNet18 (ONNX, ImageNet ön eğitimli)";

    private static readonly string[] SupportedExtensions = { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };

    private readonly object _sync = new();
    private readonly ITransformer _transformer;
    private readonly PredictionEngine<ImageData, ImageFeatures> _engine;

    public ImageFeaturizer(MLContext mlContext)
    {
        try
        {
            var pipeline = mlContext.Transforms
                .ResizeImages("Resized", ImageSize, ImageSize, nameof(ImageData.Image))
                .Append(mlContext.Transforms.ExtractPixels("Pixels", "Resized"))
                .Append(mlContext.Transforms.DnnFeaturizeImage(
                    nameof(ImageFeatures.Features),
                    m => m.ModelSelector.ResNet18(mlContext, m.OutputColumn, m.InputColumn),
                    "Pixels"));

            // Bu adımlarda öğrenilen bir şey olmadığı için boş veriyle Fit etmek yeterlidir.
            IDataView empty = mlContext.Data.LoadFromEnumerable(new List<ImageData>());
            _transformer = pipeline.Fit(empty);
            _engine = mlContext.Model.CreatePredictionEngine<ImageData, ImageFeatures>(_transformer);

            DataViewSchema outputSchema = _transformer.GetOutputSchema(empty.Schema);
            FeatureCount = outputSchema[nameof(ImageFeatures.Features)].Type is VectorDataViewType vector
                ? vector.Size
                : 0;
        }
        catch (Exception ex)
        {
            throw new ClassifierException(
                "Görüntü özellik çıkarıcısı (ResNet18 ONNX modeli) yüklenemedi. " +
                "NuGet paketlerinin geri yüklendiğinden ve 'DnnImageModels' klasörünün uygulamanın yanında olduğundan emin olun.\n\n" +
                "Ayrıntı: " + ex.Message, ex);
        }
    }

    /// <summary>Özellik vektörünün uzunluğu.</summary>
    public int FeatureCount { get; }

    public static bool IsSupportedImage(string path)
    {
        string extension = Path.GetExtension(path);
        return SupportedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Dosyadaki görüntünün özellik vektörünü döndürür.
    /// Dosya yoksa veya görüntü olarak okunamıyorsa <see cref="ClassifierException"/> fırlatır.
    /// </summary>
    public float[] Extract(string imagePath)
    {
        if (string.IsNullOrWhiteSpace(imagePath))
        {
            throw new ClassifierException("Görüntü dosyası seçilmedi.");
        }

        if (!File.Exists(imagePath))
        {
            throw new ClassifierException($"Görüntü dosyası bulunamadı: {imagePath}");
        }

        byte[] bytes;
        try
        {
            bytes = File.ReadAllBytes(imagePath);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new ClassifierException($"Görüntü dosyası okunamadı: {ex.Message}", ex);
        }

        if (bytes.Length == 0)
        {
            throw new ClassifierException("Görüntü dosyası boş.");
        }

        MLImage image;
        try
        {
            // Dosyayı bayt olarak okuyup bellekten çözmek, Türkçe karakterli yollarda da sorunsuz çalışır.
            using var stream = new MemoryStream(bytes);
            image = MLImage.CreateFromStream(stream);
        }
        catch (Exception ex)
        {
            throw new ClassifierException("Dosya geçerli bir görüntü değil veya biçimi desteklenmiyor (JPG, PNG, BMP, GIF).", ex);
        }

        using (image)
        {
            try
            {
                // PredictionEngine iş parçacığı güvenli değildir; aynı anda tek çağrıya izin verilir.
                lock (_sync)
                {
                    float[] features = _engine.Predict(new ImageData { Image = image }).Features;
                    return (float[])features.Clone();
                }
            }
            catch (Exception ex)
            {
                throw new ClassifierException("Görüntü işlenirken hata oluştu: " + ex.Message, ex);
            }
        }
    }

    public void Dispose()
    {
        _engine.Dispose();
        (_transformer as IDisposable)?.Dispose();
    }
}
