using ImageClassifier.Models;

namespace ImageClassifier.Services;

/// <summary>
/// "Her kategori için bir alt klasör" düzenindeki veri setini tarar.
/// Klasör adı etiket olarak kullanılır (ör. Dataset\Lale\*.jpg → "Lale").
/// </summary>
public static class DatasetScanner
{
    public const int MinimumCategoryCount = 2;
    public const int MinimumImagesPerCategory = 5;

    public static IReadOnlyList<DatasetCategory> Scan(string datasetFolder)
    {
        if (string.IsNullOrWhiteSpace(datasetFolder) || !Directory.Exists(datasetFolder))
        {
            throw new ClassifierException($"Veri seti klasörü bulunamadı: {datasetFolder}");
        }

        var categories = new List<DatasetCategory>();
        try
        {
            foreach (string directory in Directory.GetDirectories(datasetFolder).OrderBy(d => d, StringComparer.CurrentCultureIgnoreCase))
            {
                List<string> files = Directory.EnumerateFiles(directory)
                    .Where(ImageFeaturizer.IsSupportedImage)
                    .OrderBy(f => f, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (files.Count > 0)
                {
                    categories.Add(new DatasetCategory(Path.GetFileName(directory), files));
                }
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new ClassifierException("Veri seti klasörü okunamadı: " + ex.Message, ex);
        }

        return categories;
    }

    /// <summary>
    /// Veri setinin eğitime uygun olup olmadığını denetler; uygun değilse açıklayıcı hata fırlatır.
    /// </summary>
    public static void Validate(IReadOnlyList<DatasetCategory> categories)
    {
        if (categories.Count < MinimumCategoryCount)
        {
            throw new ClassifierException(
                $"Eğitim için en az {MinimumCategoryCount} kategori gerekir. " +
                "Veri seti klasöründe her kategori için görüntü içeren ayrı bir alt klasör olmalıdır.");
        }

        DatasetCategory? small = categories.FirstOrDefault(c => c.Files.Count < MinimumImagesPerCategory);
        if (small is not null)
        {
            throw new ClassifierException(
                $"'{small.Label}' kategorisinde yalnızca {small.Files.Count} görüntü var. " +
                $"Her kategoride en az {MinimumImagesPerCategory} görüntü olmalıdır.");
        }
    }
}
