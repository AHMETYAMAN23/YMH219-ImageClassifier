using Microsoft.ML.Data;
using Microsoft.ML.Transforms.Image;

namespace ImageClassifier.Models;

/// <summary>
/// Özellik çıkarıcıya (ResNet18) verilen bellek içi görüntü.
/// </summary>
public sealed class ImageData
{
    [ImageType(224, 224)]
    public MLImage Image { get; set; } = null!;
}

/// <summary>
/// Özellik çıkarıcının çıktısı: görüntüyü temsil eden sayı vektörü.
/// </summary>
public sealed class ImageFeatures
{
    public float[] Features { get; set; } = Array.Empty<float>();
}

/// <summary>
/// Sınıflandırıcının girdisi: etiket (eğitimde dolu, tahminde boş) + özellik vektörü.
/// </summary>
public sealed class LabeledFeatures
{
    public string Label { get; set; } = string.Empty;

    public float[] Features { get; set; } = Array.Empty<float>();
}

/// <summary>
/// Sınıflandırıcının ham çıktısı: tahmin edilen etiket ve her sınıfın olasılığı.
/// </summary>
public sealed class ClassPrediction
{
    public string PredictedLabel { get; set; } = string.Empty;

    public float[] Score { get; set; } = Array.Empty<float>();
}
