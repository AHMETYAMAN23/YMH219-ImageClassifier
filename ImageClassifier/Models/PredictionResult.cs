namespace ImageClassifier.Models;

/// <summary>
/// Bir kategorinin olasılığı (0–1 arası).
/// </summary>
public sealed record CategoryScore(string Label, float Probability)
{
    public string PercentText => $"%{Probability * 100:0.0}";
}

/// <summary>
/// Tek bir görüntü için tahmin sonucu. Hata oluştuysa <see cref="Error"/> doludur.
/// </summary>
public sealed class PredictionResult
{
    private PredictionResult(string filePath)
    {
        FilePath = filePath;
        Timestamp = DateTime.Now;
    }

    public string FilePath { get; }

    public string FileName => Path.GetFileName(FilePath);

    public DateTime Timestamp { get; }

    /// <summary>Tahmin edilen kategori (hata varsa boş).</summary>
    public string PredictedLabel { get; private init; } = string.Empty;

    /// <summary>Tahmin edilen kategorinin olasılığı (0–1).</summary>
    public float Confidence { get; private init; }

    /// <summary>Tüm kategorilerin olasılıkları, büyükten küçüğe sıralı.</summary>
    public IReadOnlyList<CategoryScore> Scores { get; private init; } = Array.Empty<CategoryScore>();

    /// <summary>Toplu tahminde klasör adından anlaşılan beklenen kategori (yoksa null).</summary>
    public string? ExpectedLabel { get; private init; }

    public string? Error { get; private init; }

    public bool IsSuccess => Error is null;

    /// <summary>Beklenen kategori biliniyorsa tahminin doğru olup olmadığı.</summary>
    public bool? IsCorrect => !IsSuccess || ExpectedLabel is null
        ? null
        : string.Equals(ExpectedLabel, PredictedLabel, StringComparison.OrdinalIgnoreCase);

    public string ConfidenceText => IsSuccess ? $"%{Confidence * 100:0.0}" : "-";

    public static PredictionResult Success(string filePath, IReadOnlyList<CategoryScore> scores, string? expectedLabel = null)
    {
        if (scores.Count == 0)
        {
            throw new ArgumentException("En az bir kategori skoru gerekli.", nameof(scores));
        }

        var sorted = scores.OrderByDescending(s => s.Probability).ToList();
        return new PredictionResult(filePath)
        {
            PredictedLabel = sorted[0].Label,
            Confidence = sorted[0].Probability,
            Scores = sorted,
            ExpectedLabel = expectedLabel,
        };
    }

    public static PredictionResult Failure(string filePath, string error, string? expectedLabel = null)
    {
        return new PredictionResult(filePath) { Error = error, ExpectedLabel = expectedLabel };
    }
}
