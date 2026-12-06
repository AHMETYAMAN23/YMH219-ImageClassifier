using System.Diagnostics;
using ImageClassifier.Models;
using Microsoft.ML;
using Microsoft.ML.Transforms;

namespace ImageClassifier.Services;

/// <summary>
/// Etiketli görüntü klasöründen yeni bir sınıflandırma modeli eğitir (kodla eğitim).
/// 1) Görüntüler eğitim/test olarak ayrılır, 2) ResNet18 ile özellik çıkarılır,
/// 3) ML.NET L-BFGS Maximum Entropy (çok sınıflı lojistik regresyon) eğitilir,
/// 4) test kümesinde doğruluk ölçülür.
/// </summary>
public sealed class ModelTrainer
{
    public const string TrainerName = "LbfgsMaximumEntropy (çok sınıflı lojistik regresyon)";

    private readonly MLContext _mlContext;
    private readonly ImageFeaturizer _featurizer;

    public ModelTrainer(MLContext mlContext, ImageFeaturizer featurizer)
    {
        _mlContext = mlContext;
        _featurizer = featurizer;
    }

    public ClassifierModel Train(
        TrainingOptions options,
        IProgress<TrainingProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        if (options.TestFraction is < 0.05 or > 0.5)
        {
            throw new ClassifierException("Test oranı %5 ile %50 arasında olmalıdır.");
        }

        IReadOnlyList<DatasetCategory> categories = DatasetScanner.Scan(options.DatasetFolder);
        DatasetScanner.Validate(categories);

        var stopwatch = Stopwatch.StartNew();
        var random = new Random(options.Seed);
        var trainFiles = new List<(string Label, string Path)>();
        var testFiles = new List<(string Label, string Path)>();

        // Her kategoriden aynı oranda test örneği ayrılır (katmanlı bölme).
        foreach (DatasetCategory category in categories)
        {
            List<string> shuffled = category.Files.OrderBy(_ => random.Next()).ToList();
            int testCount = Math.Clamp((int)Math.Round(shuffled.Count * options.TestFraction), 1, shuffled.Count - 1);
            testFiles.AddRange(shuffled.Take(testCount).Select(f => (category.Label, f)));
            trainFiles.AddRange(shuffled.Skip(testCount).Select(f => (category.Label, f)));
        }

        int total = trainFiles.Count + testFiles.Count;
        int done = 0;
        int skipped = 0;

        List<LabeledFeatures> Featurize(List<(string Label, string Path)> files, string stage)
        {
            var rows = new List<LabeledFeatures>(files.Count);
            foreach ((string label, string path) in files)
            {
                cancellationToken.ThrowIfCancellationRequested();
                try
                {
                    rows.Add(new LabeledFeatures { Label = label, Features = _featurizer.Extract(path) });
                }
                catch (ClassifierException)
                {
                    skipped++; // Bozuk görüntü eğitimi durdurmaz, atlanır.
                }

                done++;
                progress?.Report(new TrainingProgress($"{stage}: {Path.GetFileName(path)}", done, total));
            }

            return rows;
        }

        List<LabeledFeatures> trainRows = Featurize(trainFiles, "Özellik çıkarılıyor (eğitim)");
        List<LabeledFeatures> testRows = Featurize(testFiles, "Özellik çıkarılıyor (test)");

        if (trainRows.Select(r => r.Label).Distinct().Count() < DatasetScanner.MinimumCategoryCount)
        {
            throw new ClassifierException("Okunabilen görüntüler en az iki kategoriye ait olmalıdır.");
        }

        progress?.Report(new TrainingProgress("Sınıflandırıcı eğitiliyor...", total, total));
        cancellationToken.ThrowIfCancellationRequested();

        var schema = ClassifierModel.CreateSchemaDefinition(_featurizer.FeatureCount);
        IDataView trainData = _mlContext.Data.LoadFromEnumerable(trainRows, schema);

        var pipeline = _mlContext.Transforms.Conversion
            .MapValueToKey(
                ClassifierModel.LabelKeyColumn,
                nameof(LabeledFeatures.Label),
                keyOrdinality: ValueToKeyMappingEstimator.KeyOrdinality.ByValue)
            .Append(_mlContext.MulticlassClassification.Trainers.LbfgsMaximumEntropy(
                ClassifierModel.LabelKeyColumn,
                nameof(LabeledFeatures.Features)))
            .Append(_mlContext.Transforms.Conversion.MapKeyToValue(
                nameof(ClassPrediction.PredictedLabel),
                nameof(ClassPrediction.PredictedLabel)));

        ITransformer transformer;
        try
        {
            transformer = pipeline.Fit(trainData);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            throw new ClassifierException("Model eğitilirken hata oluştu: " + ex.Message, ex);
        }

        // Test kümesinde değerlendirme
        progress?.Report(new TrainingProgress("Test kümesinde değerlendiriliyor...", total, total));
        IDataView testData = _mlContext.Data.LoadFromEnumerable(testRows, schema);
        List<ClassPrediction> predictions = _mlContext.Data
            .CreateEnumerable<ClassPrediction>(transformer.Transform(testData), reuseRowObject: false)
            .ToList();

        var categoryResults = new List<CategoryAccuracy>();
        int correctTotal = 0;
        foreach (string label in trainRows.Select(r => r.Label).Distinct().OrderBy(l => l, StringComparer.Ordinal))
        {
            int testCount = 0;
            int correct = 0;
            for (int i = 0; i < testRows.Count; i++)
            {
                if (testRows[i].Label != label)
                {
                    continue;
                }

                testCount++;
                if (predictions[i].PredictedLabel == label)
                {
                    correct++;
                }
            }

            correctTotal += correct;
            categoryResults.Add(new CategoryAccuracy(label, trainRows.Count(r => r.Label == label), testCount, correct));
        }

        stopwatch.Stop();

        var info = new ModelInfo
        {
            TrainedAt = DateTime.Now,
            TrainImageCount = trainRows.Count,
            TestImageCount = testRows.Count,
            TestAccuracy = testRows.Count == 0 ? 0 : (double)correctTotal / testRows.Count,
            TrainingSeconds = Math.Round(stopwatch.Elapsed.TotalSeconds, 1),
            Featurizer = ImageFeaturizer.Description,
            Trainer = TrainerName,
            Environment = $"CPU ({Environment.ProcessorCount} mantıksal çekirdek), GPU kullanılmadı, {System.Runtime.InteropServices.RuntimeInformation.OSDescription}",
            Categories = categoryResults,
        };

        var model = new ClassifierModel(_mlContext, transformer, trainData.Schema, info, filePath: null);
        info.Labels = model.Labels.ToList();

        string skippedNote = skipped > 0 ? $" ({skipped} görüntü okunamadığı için atlandı)" : string.Empty;
        progress?.Report(new TrainingProgress($"Eğitim tamamlandı{skippedNote}.", total, total));
        return model;
    }
}
