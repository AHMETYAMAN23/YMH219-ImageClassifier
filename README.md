# YMH219 – ML.NET ile Görüntü Sınıflandırma

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi. **ML.NET** kullanılarak, seçilen bir görüntünün hangi kategoriye ait olduğunu tahmin eden bir Windows Forms uygulamasıdır. Model **kodla** eğitilir (depodaki 5 kategorili çiçek veri setiyle eğitilmiş hazır bir model de gelir), ardından eğitilen model uygulamadan çağrılarak tahmin alınır: seçilen görüntü `PictureBox`'ta gösterilir, tahmin edilen etiket ile **güven skoru** ve **tüm sınıfların olasılıkları** arayüzde listelenir.

## Kullanılan Teknolojiler

| Teknoloji | Açıklama |
|---|---|
| C# / .NET 8 | `net8.0-windows`, x64 |
| Windows Forms | PictureBox, ListView, ProgressBar, StatusStrip, özel çizimli skor grafiği (`ScoreChart`) |
| **NuGet: `Microsoft.ML` 6.0.0** | `MLContext`, veri hattı, `LbfgsMaximumEntropy` çok sınıflı eğitici, `PredictionEngine`, model kaydet/yükle |
| **NuGet: `Microsoft.ML.ImageAnalytics` 6.0.0** | `MLImage`, `ResizeImages`, `ExtractPixels` (görüntünün modele verilmesi) |
| **NuGet: `Microsoft.ML.OnnxTransformer` 6.0.0** + **`Microsoft.ML.OnnxRuntime` 1.32.0** | ONNX modelini ML.NET hattında çalıştırma (CPU) |
| **NuGet: `Microsoft.ML.DnnImageFeaturizer.ResNet18` 0.24.0** | ImageNet ile ön eğitimli ResNet18 ağı (`DnnFeaturizeImage`) – görüntüden 512 özellik çıkarır |
| `System.Text.Json`, `StreamWriter` | Model bilgisi (.json) ve tahmin sonuçlarının .csv / .txt kaydı |

## Model Nasıl Çalışıyor? (transfer öğrenme)

```
Görüntü dosyası → MLImage → 224x224'e yeniden boyutlandır → pikselleri çıkar
      → ResNet18 (ön eğitimli, ONNX) → 512 sayılık özellik vektörü
      → LbfgsMaximumEntropy (bu projede eğitilen sınıflandırıcı) → her kategori için olasılık
```

- **ResNet18** kısmı eğitilmez; görüntüyü sayılara çeviren hazır bir "özellik çıkarıcı" olarak kullanılır (`ImageFeaturizer`).
- Yalnızca son katman, yani **çok sınıflı lojistik regresyon** (`LbfgsMaximumEntropy`) bizim veri setimizle eğitilir (`ModelTrainer`). Bu yüzden eğitim GPU gerektirmez ve saniyeler sürer.
- Eğitilen sınıflandırıcı `Model/cicek-modeli.zip` (yaklaşık 5 KB) olarak kaydedilir; uygulama açılışta bu dosyayı yükler (`ClassifierModel.Load`) ve `Predict` çağrısı için kullanır.

## Veri Seti ve Eğitim Ortamı

| | |
|---|---|
| Veri seti | TensorFlow **flower_photos** veri setinin küçük bir alt kümesi (CC BY 2.0) – ayrıntı ve fotoğrafçı listesi: [`Dataset/KAYNAK-VE-LISANS.md`](Dataset/KAYNAK-VE-LISANS.md) |
| Kategori sayısı | **5**: Ayçiçeği, Gül, Karahindiba, Lale, Papatya |
| Görüntü sayısı | `Dataset/` içinde kategori başına 80, toplam **400** görüntü (en uzun kenar 256 piksel, ~6 MB) |
| Eğitim / test bölmesi | Her kategoriden %20 test: **320 eğitim + 80 test** (katmanlı, sabit tohum) |
| Test doğruluğu | **%77,5** (80 test görüntüsünde 62 doğru) |
| Ek deneme | Eğitimde hiç kullanılmayan `samples/` klasöründeki 30 görüntüde **27 doğru (%90)** |
| Eğitim ortamı | **CPU** (16 mantıksal çekirdek), **GPU kullanılmadı**, Windows 11, .NET 8 |
| Eğitim süresi | Yaklaşık 10 saniye (özellik çıkarma dahil) |

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11 (64 bit), Visual Studio 2022 (17.8+, ".NET masaüstü geliştirme" iş yükü) veya .NET 8 SDK. İlk derlemede NuGet paketleri (ön eğitimli ResNet18 modeli dahil) internetten indirilir.

```bash
git clone https://github.com/AHMETYAMAN23/YMH219-ImageClassifier.git
```

`ImageClassifier.sln` dosyasını Visual Studio ile açıp **F5** ile çalıştırın ya da:

```bash
dotnet run --project ImageClassifier/ImageClassifier.csproj
```

Model eğitmeniz gerekmez; hazır model depoyla birlikte gelir.

## Kullanım

1. **Görüntü Seç...** ile bir resim seçin (veya resmi pencereye sürükleyip bırakın). Deneme için `samples/` klasöründeki görüntüler kullanılabilir.
2. Görüntü solda gösterilir; sağda **tahmin edilen kategori**, **güven skoru** ve **tüm kategorilerin skorları** çubuk grafik olarak görünür.
3. **Klasör Seç (Toplu Tahmin)...** ile bir klasördeki tüm görüntüler sırayla tahmin edilir. Görüntünün bulunduğu klasörün adı bir kategori adıyla aynıysa (ör. `samples/Lale`) "Beklenen" sütunu dolar ve doğruluk hesaplanır.
4. Listede bir satıra tıklayınca o görüntü ve skorları yeniden gösterilir.
5. **Sonuçları Dosyaya Kaydet...** ile liste `.csv` (Excel) veya `.txt` olarak kaydedilir.
6. **Modeli Eğit...** ile kendi veri setinizden yeni model eğitebilirsiniz: her kategori için bir alt klasör içeren klasörü seçin (klasör adı = etiket), **Eğitimi Başlat**'a basın, sonuçtaki test doğruluğunu görün ve **Modeli Kaydet ve Kullan...** deyin. **Model Yükle...** ile daha önce kaydedilmiş bir model açılır.

## Özellikler

**Asgari gereksinimler**
- 5 kategorili etiketli görüntü veri setiyle **kodla eğitilmiş** ML.NET modeli.
- Kullanıcı görüntü seçer, uygulama tahmin edilen kategoriyi gösterir.
- Seçilen görüntü `PictureBox`'ta gösterilir.
- Tahmin edilen etiket ve **güven skoru (olasılık)** gösterilir; skor düşükse "düşük güven" uyarısı verilir.
- **Hata yönetimi:** bulunamayan / boş / görüntü olmayan dosya, bulunamayan veya bozuk model dosyası, uyumsuz model, geçersiz veri seti klasörü durumlarında uygulama kapanmaz, anlaşılır bir mesaj gösterir.

**İsteğe bağlı geliştirmeler (hepsi yapıldı)**
- **Üç veya daha fazla kategori:** 5 kategori.
- **Tüm sınıfların güven skorlarını listeleme:** çubuk grafik + yüzde değerleri.
- **Bir klasördeki tüm görüntüleri toplu tahmin etme:** alt klasörler dahil, ilerleme çubuğu, durdurma butonu, beklenen etiket ve doğruluk özeti.
- **Tahmin sonuçlarını dosyaya kaydetme:** `.csv` (her sınıfın olasılığıyla) veya `.txt` rapor.

**Ek olarak**
- Arayüzden yeni model eğitme (kategori listesi, ilerleme, kategori bazında test doğruluğu), model kaydetme/yükleme.
- Sürükle-bırak ile görüntü veya klasör verme.
- Uzun işlemler (model yükleme, tahmin, eğitim) arka planda `Task.Run` ile yapılır; arayüz donmaz.

## Ekran Görüntüleri

Tek görüntü tahmini – tahmin, güven skoru ve tüm sınıfların skorları:

![Tek görüntü tahmini](docs/screenshots/01-tek-goruntu.png)

Klasörün toplu tahmini – beklenen etiket, doğru/yanlış ve doğruluk özeti:

![Toplu tahmin](docs/screenshots/02-toplu-tahmin.png)

Arayüzden model eğitme – kategori bazında test doğruluğu:

![Model eğitimi](docs/screenshots/03-egitim.png)

## Proje Yapısı ve Sınıf Tasarımı

```
Dataset/                         Eğitim veri seti (kategori başına bir klasör) + kaynak/lisans
samples/                         Eğitimde kullanılmayan deneme görüntüleri
ImageClassifier/
├── Program.cs
├── MainForm.cs                  Ana pencere: görüntü seçme, tahmin gösterimi, toplu tahmin, kaydetme
├── Model/
│   ├── cicek-modeli.zip         Eğitilmiş ML.NET modeli (çıktı klasörüne kopyalanır)
│   └── cicek-modeli.json        Model bilgisi: kategoriler, doğruluk, eğitim ortamı
├── Models/
│   ├── MlData.cs                ML.NET giriş/çıkış sınıfları (ImageData, LabeledFeatures, ClassPrediction...)
│   ├── PredictionResult.cs      Tahmin sonucu + CategoryScore (record)
│   └── TrainingModels.cs        TrainingOptions, TrainingProgress, ModelInfo, CategoryAccuracy
├── Services/
│   ├── ImageFeaturizer.cs       Görüntü → ResNet18 özellik vektörü (dosya/görüntü hata kontrolleri)
│   ├── DatasetScanner.cs        Veri seti klasörünü tarama ve doğrulama
│   ├── ModelTrainer.cs          Eğitim/test bölme, LbfgsMaximumEntropy eğitimi, değerlendirme
│   ├── ClassifierModel.cs       Eğitilmiş modeli yükleme, kaydetme, skor hesaplama
│   ├── ImagePredictor.cs        Tek görüntü ve klasör için tahmin (Predict / PredictMany)
│   ├── ResultExporter.cs        Sonuçları .csv / .txt dosyasına yazma
│   └── ClassifierException.cs   Kullanıcıya gösterilecek hata türü
└── UI/
    ├── ScoreChart.cs            Skorları çubuk grafikle çizen özel kontrol
    └── TrainingForm.cs          Eğitim penceresi
```

- **Sorumlulukların ayrılması:** Formlar ML.NET sınıflarını doğrudan kullanmaz; tüm makine öğrenmesi işlemleri `Services` altındaki sınıflardadır.
- **Kapsülleme:** `PredictionResult` yalnızca `Success` / `Failure` fabrika metotlarıyla oluşturulur ve sonradan değiştirilemez.
- **Hata yönetimi:** Servisler düşük seviyeli hataları (`IOException`, ONNX/ML.NET hataları) yakalayıp Türkçe mesajlı `ClassifierException`'a çevirir; formlar bunu mesaj kutusunda gösterir. Toplu tahminde bozuk dosya işlemi durdurmaz, o satır "Hata" olarak listelenir.
- **Kaynak yönetimi:** `PredictionEngine`, model ve görüntü nesneleri `IDisposable` ile serbest bırakılır. `PredictionEngine` iş parçacığı güvenli olmadığı için çağrılar `lock` ile korunur.
- Görüntüler bayt olarak okunup bellekten açılır; böylece Türkçe karakterli yollar (ör. `Masaüstü`, `Gül`) sorun çıkarmaz ve dosyalar kilitlenmez.

## Bilinen Sınırlamalar / Geliştirme Notları

- Model yalnızca eğitildiği 5 çiçek türünü bilir; başka bir nesnenin (ör. kedi) fotoğrafı verilse de bu 5 kategoriden birini seçer. Güven skorunun düşük olması bu durumun işaretidir, ancak "bilinmeyen" sınıfı yoktur.
- Veri seti küçük tutulduğu için (kategori başına 64 eğitim görüntüsü) test doğruluğu %77,5'tir; birbirine benzeyen Lale–Gül ve Papatya–Ayçiçeği görüntülerinde hata yapabilir. Kategori başına daha fazla görüntü ile doğruluk artırılabilir.
- Test kümesi küçük (80 görüntü) olduğundan doğruluk değeri kaba bir tahmindir.
- ResNet18 özellik çıkarıcı sabittir (ince ayar / fine-tuning yapılmaz) ve yalnızca CPU'da çalışır; GPU desteği eklenmemiştir.
- Bu uygulamayla eğitilen modeller yalnızca bu uygulamayla (aynı özellik çıkarıcıyla) kullanılabilir; Model Builder'ın ürettiği modeller yüklenemez.
- Uygulama yalnızca Windows x64 üzerinde denenmiştir.

## Öğrenci Bilgileri

- **Ad Soyad:** Ahmet Yaman
- **Öğrenci No:** 250541014
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
