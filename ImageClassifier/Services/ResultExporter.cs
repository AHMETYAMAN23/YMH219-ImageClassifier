using System.Globalization;
using System.Text;
using ImageClassifier.Models;

namespace ImageClassifier.Services;

/// <summary>
/// Tahmin sonuçlarını .csv (Excel ile açılabilir) veya .txt (okunabilir rapor) dosyasına yazar.
/// </summary>
public static class ResultExporter
{
    public static void Save(string path, IReadOnlyList<PredictionResult> results, IReadOnlyList<string> labels, string modelSummary)
    {
        if (results.Count == 0)
        {
            throw new ClassifierException("Kaydedilecek tahmin sonucu yok.");
        }

        try
        {
            bool csv = string.Equals(Path.GetExtension(path), ".csv", StringComparison.OrdinalIgnoreCase);
            // BOM'lu UTF-8: Türkçe karakterler Excel'de doğru görünür.
            using var writer = new StreamWriter(path, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
            if (csv)
            {
                WriteCsv(writer, results, labels);
            }
            else
            {
                WriteText(writer, results, modelSummary);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            throw new ClassifierException("Sonuçlar kaydedilemedi: " + ex.Message, ex);
        }
    }

    private static void WriteCsv(TextWriter writer, IReadOnlyList<PredictionResult> results, IReadOnlyList<string> labels)
    {
        var culture = CultureInfo.GetCultureInfo("tr-TR");
        var header = new List<string> { "Zaman", "Dosya", "Tahmin", "Güven (%)", "Beklenen", "Doğru mu", "Hata" };
        header.AddRange(labels.Select(l => l + " (%)"));
        writer.WriteLine(string.Join(';', header.Select(Escape)));

        foreach (PredictionResult result in results)
        {
            var cells = new List<string>
            {
                result.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"),
                result.FilePath,
                result.PredictedLabel,
                result.IsSuccess ? (result.Confidence * 100).ToString("0.00", culture) : string.Empty,
                result.ExpectedLabel ?? string.Empty,
                result.IsCorrect switch { true => "Evet", false => "Hayır", _ => string.Empty },
                result.Error ?? string.Empty,
            };

            foreach (string label in labels)
            {
                CategoryScore? score = result.Scores.FirstOrDefault(s => s.Label == label);
                cells.Add(score is null ? string.Empty : (score.Probability * 100).ToString("0.00", culture));
            }

            writer.WriteLine(string.Join(';', cells.Select(Escape)));
        }
    }

    private static void WriteText(TextWriter writer, IReadOnlyList<PredictionResult> results, string modelSummary)
    {
        writer.WriteLine("YMH219 - ML.NET Görüntü Sınıflandırma - Tahmin Sonuçları");
        writer.WriteLine($"Kayıt zamanı : {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
        writer.WriteLine($"Model        : {modelSummary}");
        writer.WriteLine($"Görüntü sayısı: {results.Count}");

        int labeled = results.Count(r => r.IsCorrect.HasValue);
        if (labeled > 0)
        {
            int correct = results.Count(r => r.IsCorrect == true);
            writer.WriteLine($"Doğruluk     : {correct}/{labeled} (%{100.0 * correct / labeled:0.0})");
        }

        writer.WriteLine(new string('-', 78));

        foreach (PredictionResult result in results)
        {
            writer.WriteLine($"[{result.Timestamp:HH:mm:ss}] {result.FilePath}");
            if (!result.IsSuccess)
            {
                writer.WriteLine($"    HATA: {result.Error}");
                continue;
            }

            string expected = result.ExpectedLabel is null
                ? string.Empty
                : $"  (beklenen: {result.ExpectedLabel} → {(result.IsCorrect == true ? "doğru" : "yanlış")})";
            writer.WriteLine($"    Tahmin: {result.PredictedLabel}  Güven: {result.ConfidenceText}{expected}");
            writer.WriteLine("    Tüm skorlar: " + string.Join(", ", result.Scores.Select(s => $"{s.Label} {s.PercentText}")));
        }
    }

    private static string Escape(string value)
    {
        return value.Contains(';') || value.Contains('"') || value.Contains('\n')
            ? "\"" + value.Replace("\"", "\"\"") + "\""
            : value;
    }
}
