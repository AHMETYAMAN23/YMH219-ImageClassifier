namespace ImageClassifier.Models;

/// <summary>
/// Veri setindeki bir kategori (alt klasör) ve içindeki görüntü dosyaları.
/// </summary>
public sealed record DatasetCategory(string Label, IReadOnlyList<string> Files);

/// <summary>
/// Eğitim ayarları.
/// </summary>
public sealed record TrainingOptions(string DatasetFolder, double TestFraction = 0.2, int Seed = 219);

/// <summary>
/// Eğitim sırasında arayüze bildirilen ilerleme.
/// </summary>
public sealed record TrainingProgress(string Message, int Current, int Total);

/// <summary>
/// Bir kategorinin test kümesindeki başarısı.
/// </summary>
public sealed record CategoryAccuracy(string Label, int TrainCount, int TestCount, int Correct)
{
    public double Accuracy => TestCount == 0 ? 0 : (double)Correct / TestCount;
}

/// <summary>
/// Modelle birlikte saklanan bilgi (model dosyasının yanındaki .json).
/// </summary>
public sealed class ModelInfo
{
    public List<string> Labels { get; set; } = new();

    public DateTime TrainedAt { get; set; }

    public int TrainImageCount { get; set; }

    public int TestImageCount { get; set; }

    public double TestAccuracy { get; set; }

    public double TrainingSeconds { get; set; }

    public string Featurizer { get; set; } = string.Empty;

    public string Trainer { get; set; } = string.Empty;

    public string Environment { get; set; } = string.Empty;

    public List<CategoryAccuracy> Categories { get; set; } = new();

    public string Summary =>
        $"{Labels.Count} kategori ({string.Join(", ", Labels)}) • test doğruluğu %{TestAccuracy * 100:0.0} • {TrainedAt:dd.MM.yyyy HH:mm}";
}
