namespace ImageClassifier.Services;

/// <summary>
/// Kullanıcıya gösterilebilecek, anlaşılır mesaj taşıyan sınıflandırma hatası
/// (görüntü okunamadı, model bulunamadı, veri seti geçersiz vb.).
/// </summary>
public sealed class ClassifierException : Exception
{
    public ClassifierException(string message)
        : base(message)
    {
    }

    public ClassifierException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
