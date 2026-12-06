using ImageClassifier.Models;
using ImageClassifier.Services;
using ImageClassifier.UI;
using Microsoft.ML;

namespace ImageClassifier;

/// <summary>
/// Ana pencere: görüntü seçme, tahmini ve tüm sınıf skorlarını gösterme,
/// klasörü toplu tahmin etme, sonuçları kaydetme, model yükleme ve eğitme.
/// ML.NET işlemleri servis sınıflarındadır; form yalnızca arayüzü yönetir.
/// </summary>
public partial class MainForm : Form
{
    private const string DefaultModelFile = "cicek-modeli.zip";
    private const string ImageFilter = "Görüntü dosyaları|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Tüm dosyalar|*.*";

    private readonly MLContext _mlContext = new(seed: 219);
    private readonly List<PredictionResult> _results = new();

    private ImageFeaturizer? _featurizer;
    private ClassifierModel? _model;
    private ImagePredictor? _predictor;
    private CancellationTokenSource? _batchCancellation;
    private bool _busy;

    public MainForm()
    {
        InitializeComponent();
        UpdateButtons();
    }

    // ---------------------------------------------------------------- Başlangıç

    private async void MainForm_Shown(object? sender, EventArgs e)
    {
        SetBusy(true, "Özellik çıkarıcı (ResNet18) yükleniyor...");
        try
        {
            // ONNX modelinin yüklenmesi birkaç saniye sürebilir; arayüz donmasın diye arka planda yapılır.
            _featurizer = await Task.Run(() => new ImageFeaturizer(_mlContext));
        }
        catch (ClassifierException ex)
        {
            SetBusy(false, "Özellik çıkarıcı yüklenemedi");
            lblModel.Text = "Model: kullanılamıyor";
            ShowError(ex.Message);
            return;
        }

        string defaultModelPath = Path.Combine(AppContext.BaseDirectory, "Model", DefaultModelFile);
        try
        {
            ClassifierModel model = await Task.Run(() => ClassifierModel.Load(_mlContext, defaultModelPath));
            SetModel(model);
            SetBusy(false, "Hazır");
        }
        catch (ClassifierException ex)
        {
            SetBusy(false, "Model yok");
            lblModel.Text = "Model: yüklenmedi";
            MessageBox.Show(this,
                ex.Message + "\n\n\"Model Yükle...\" ile bir model dosyası seçebilir veya \"Modeli Eğit...\" ile yeni bir model eğitebilirsiniz.",
                "Model bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _batchCancellation?.Cancel();
    }

    // ---------------------------------------------------------------- Model

    /// <summary>
    /// Yeni modeli etkin yapar; uyumsuzsa eski model korunur ve hata fırlatılır.
    /// </summary>
    private void SetModel(ClassifierModel model)
    {
        if (_featurizer is null)
        {
            throw new ClassifierException("Özellik çıkarıcı hazır değil.");
        }

        var predictor = new ImagePredictor(_featurizer, model); // uyumsuz modelde burada hata verir
        ClassifierModel? old = _model;
        _model = model;
        _predictor = predictor;
        if (!ReferenceEquals(old, model))
        {
            old?.Dispose();
        }

        string name = model.FilePath is null ? "(kaydedilmedi)" : Path.GetFileName(model.FilePath);
        lblModel.Text = $"Model: {name} — {model.Info.Summary}";
        ClearPrediction();
        UpdateButtons();
    }

    private void btnLoadModel_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Model dosyası seç",
            Filter = "ML.NET modeli (*.zip)|*.zip|Tüm dosyalar|*.*",
            InitialDirectory = Path.Combine(AppContext.BaseDirectory, "Model"),
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        ClassifierModel? loaded = null;
        try
        {
            loaded = ClassifierModel.Load(_mlContext, dialog.FileName);
            SetModel(loaded);
            SetStatus("Model yüklendi");
        }
        catch (ClassifierException ex)
        {
            if (!ReferenceEquals(loaded, _model))
            {
                loaded?.Dispose();
            }

            ShowError(ex.Message);
        }
    }

    private void btnTrain_Click(object? sender, EventArgs e)
    {
        if (_featurizer is null)
        {
            return;
        }

        using var form = new TrainingForm(_mlContext, _featurizer);
        if (form.ShowDialog(this) == DialogResult.OK && form.TrainedModel is not null)
        {
            try
            {
                SetModel(form.TrainedModel);
                SetStatus("Yeni model kullanılıyor");
            }
            catch (ClassifierException ex)
            {
                ShowError(ex.Message);
            }
        }
    }

    // ---------------------------------------------------------------- Tek görüntü

    private async void btnSelectImage_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog { Title = "Sınıflandırılacak görüntüyü seç", Filter = ImageFilter };
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            await ClassifyImageAsync(dialog.FileName);
        }
    }

    private async Task ClassifyImageAsync(string path)
    {
        if (_predictor is null || _busy)
        {
            return;
        }

        ImagePredictor predictor = _predictor;
        SetBusy(true, "Tahmin yapılıyor...");
        ShowPreview(path);

        PredictionResult result;
        try
        {
            result = await Task.Run(() => predictor.Predict(path));
        }
        catch (ClassifierException ex)
        {
            result = PredictionResult.Failure(path, ex.Message);
        }

        AddResult(result);
        ShowResult(result);
        UpdateSummary();
        SetBusy(false, result.IsSuccess ? "Tahmin tamamlandı" : "Tahmin yapılamadı");

        if (!result.IsSuccess)
        {
            ShowError(result.Error!);
        }
    }

    // ---------------------------------------------------------------- Toplu tahmin

    private async void btnSelectFolder_Click(object? sender, EventArgs e)
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = "İçindeki tüm görüntülerin tahmin edileceği klasörü seçin",
            UseDescriptionForTitle = true,
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            await ClassifyFolderAsync(dialog.SelectedPath);
        }
    }

    private async Task ClassifyFolderAsync(string folder)
    {
        if (_predictor is null || _busy)
        {
            return;
        }

        IReadOnlyList<string> files;
        try
        {
            files = ImagePredictor.FindImages(folder, chkSubfolders.Checked);
        }
        catch (ClassifierException ex)
        {
            ShowError(ex.Message);
            return;
        }

        if (files.Count == 0)
        {
            MessageBox.Show(this, "Seçilen klasörde desteklenen görüntü dosyası (JPG, PNG, BMP, GIF) bulunamadı.",
                "Toplu tahmin", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        ImagePredictor predictor = _predictor;
        _batchCancellation?.Dispose();
        _batchCancellation = new CancellationTokenSource();
        CancellationToken token = _batchCancellation.Token;

        int firstIndex = _results.Count;
        prgBatch.Maximum = files.Count;
        prgBatch.Value = 0;
        SetBusy(true, $"Toplu tahmin: 0/{files.Count}", batchRunning: true);

        var progress = new Progress<PredictionResult>(result =>
        {
            AddResult(result);
            prgBatch.Value = Math.Min(prgBatch.Maximum, prgBatch.Value + 1);
            SetStatus($"Toplu tahmin: {prgBatch.Value}/{files.Count}");
        });

        IReadOnlyList<PredictionResult> batch = await Task.Run(() => predictor.PredictMany(files, progress, token));

        bool cancelled = token.IsCancellationRequested;
        SetBusy(false, cancelled ? $"Toplu tahmin durduruldu ({batch.Count}/{files.Count})" : "Toplu tahmin tamamlandı");
        UpdateSummary();

        // Toplu tahminin ilk satırı seçilerek görüntüsü ve skorları gösterilir.
        if (lvResults.Items.Count > firstIndex)
        {
            lvResults.Items[firstIndex].Selected = true;
            lvResults.Items[firstIndex].EnsureVisible();
        }
    }

    private void btnStopBatch_Click(object? sender, EventArgs e)
    {
        _batchCancellation?.Cancel();
    }

    // ---------------------------------------------------------------- Sürükle-bırak

    private void MainForm_DragEnter(object? sender, DragEventArgs e)
    {
        bool hasFile = e.Data?.GetDataPresent(DataFormats.FileDrop) == true;
        e.Effect = hasFile && !_busy && _predictor is not null ? DragDropEffects.Copy : DragDropEffects.None;
    }

    private async void MainForm_DragDrop(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetData(DataFormats.FileDrop) is not string[] { Length: > 0 } paths)
        {
            return;
        }

        if (Directory.Exists(paths[0]))
        {
            await ClassifyFolderAsync(paths[0]);
        }
        else
        {
            await ClassifyImageAsync(paths[0]);
        }
    }

    // ---------------------------------------------------------------- Sonuç listesi

    private void AddResult(PredictionResult result)
    {
        _results.Add(result);

        string outcome = !result.IsSuccess
            ? "Hata: " + result.Error
            : result.IsCorrect switch { true => "✓ Doğru", false => "✗ Yanlış", _ => "-" };

        var item = new ListViewItem(new[]
        {
            _results.Count.ToString(),
            result.Timestamp.ToString("HH:mm:ss"),
            result.FileName,
            result.IsSuccess ? result.PredictedLabel : "-",
            result.ConfidenceText,
            result.ExpectedLabel ?? "-",
            outcome,
        })
        {
            Tag = result,
            ToolTipText = result.FilePath,
        };

        if (!result.IsSuccess)
        {
            item.ForeColor = Color.Firebrick;
        }
        else if (result.IsCorrect == false)
        {
            item.ForeColor = Color.DarkOrange;
        }

        lvResults.Items.Add(item);
        item.EnsureVisible();
        UpdateButtons();
    }

    private void lvResults_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (lvResults.SelectedItems.Count == 1 && lvResults.SelectedItems[0].Tag is PredictionResult result)
        {
            ShowPreview(result.FilePath);
            ShowResult(result);
        }
    }

    private void btnClearResults_Click(object? sender, EventArgs e)
    {
        _results.Clear();
        lvResults.Items.Clear();
        prgBatch.Value = 0;
        UpdateSummary();
        UpdateButtons();
    }

    private void btnSaveResults_Click(object? sender, EventArgs e)
    {
        if (_results.Count == 0 || _model is null)
        {
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Tahmin sonuçlarını kaydet",
            Filter = "CSV dosyası (Excel) (*.csv)|*.csv|Metin dosyası (*.txt)|*.txt",
            FileName = $"tahmin-sonuclari-{DateTime.Now:yyyyMMdd-HHmm}",
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            ResultExporter.Save(dialog.FileName, _results, _model.Labels, _model.Info.Summary);
            SetStatus($"{_results.Count} sonuç kaydedildi: {Path.GetFileName(dialog.FileName)}");
        }
        catch (ClassifierException ex)
        {
            ShowError(ex.Message);
        }
    }

    private void UpdateSummary()
    {
        if (_results.Count == 0)
        {
            lblBatchSummary.Text = "Henüz tahmin yok.";
            return;
        }

        int errors = _results.Count(r => !r.IsSuccess);
        int labeled = _results.Count(r => r.IsCorrect.HasValue);
        string text = $"{_results.Count} görüntü";
        if (errors > 0)
        {
            text += $" • {errors} hata";
        }

        if (labeled > 0)
        {
            int correct = _results.Count(r => r.IsCorrect == true);
            text += $" • doğruluk {correct}/{labeled} (%{100.0 * correct / labeled:0.0})";
        }

        lblBatchSummary.Text = text;
    }

    // ---------------------------------------------------------------- Görüntü ve tahmin gösterimi

    /// <summary>
    /// Görüntüyü PictureBox'ta gösterir. Dosya kilitlenmesin diye bayt olarak okunup bellekten açılır.
    /// </summary>
    private void ShowPreview(string path)
    {
        Image? old = picPreview.Image;
        picPreview.Image = null;
        old?.Dispose();

        try
        {
            using var stream = new MemoryStream(File.ReadAllBytes(path));
            using Image loaded = Image.FromStream(stream);
            picPreview.Image = new Bitmap(loaded);
            lblFile.Text = path;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or OutOfMemoryException)
        {
            // Image.FromStream geçersiz görüntüde ArgumentException / OutOfMemoryException fırlatır.
            lblFile.Text = "Önizleme gösterilemiyor: " + Path.GetFileName(path);
        }
    }

    private void ShowResult(PredictionResult result)
    {
        if (!result.IsSuccess)
        {
            lblPredicted.Text = "Tahmin yapılamadı";
            lblPredicted.ForeColor = Color.Firebrick;
            lblConfidence.Text = result.Error;
            lblConfidence.ForeColor = Color.Firebrick;
            scoreChart.Scores = Array.Empty<CategoryScore>();
            scoreChart.EmptyText = "Bu dosya için skor yok.";
            return;
        }

        lblPredicted.Text = result.PredictedLabel;
        lblPredicted.ForeColor = Color.FromArgb(36, 52, 71);

        (string note, Color color) = result.Confidence switch
        {
            >= 0.80f => ("yüksek güven", Color.FromArgb(46, 160, 67)),
            >= 0.50f => ("orta güven", Color.DarkOrange),
            _ => ("düşük güven — tahmin yanlış olabilir", Color.Firebrick),
        };

        string expected = result.IsCorrect switch
        {
            true => $"   •   beklenen: {result.ExpectedLabel} ✓",
            false => $"   •   beklenen: {result.ExpectedLabel} ✗",
            _ => string.Empty,
        };

        lblConfidence.Text = $"Güven skoru: {result.ConfidenceText} ({note}){expected}";
        lblConfidence.ForeColor = color;
        scoreChart.Scores = result.Scores;
    }

    private void ClearPrediction()
    {
        lblPredicted.Text = "—";
        lblPredicted.ForeColor = Color.FromArgb(36, 52, 71);
        lblConfidence.Text = "Güven skoru: —";
        lblConfidence.ForeColor = Color.DimGray;
        scoreChart.EmptyText = "Henüz tahmin yapılmadı.";
        scoreChart.Scores = Array.Empty<CategoryScore>();
    }

    // ---------------------------------------------------------------- Durum yönetimi

    private void SetBusy(bool busy, string status, bool batchRunning = false)
    {
        _busy = busy;
        btnStopBatch.Enabled = busy && batchRunning;
        btnStopBatch.BackColor = btnStopBatch.Enabled ? Color.FromArgb(200, 60, 60) : Color.FromArgb(120, 130, 140);
        UseWaitCursor = busy && !batchRunning;
        SetStatus(status);
        UpdateButtons();
    }

    private void UpdateButtons()
    {
        bool ready = !_busy && _featurizer is not null;
        bool canPredict = ready && _predictor is not null;

        SetToolbarButton(btnSelectImage, canPredict, Color.FromArgb(46, 160, 67));
        SetToolbarButton(btnSelectFolder, canPredict, Color.FromArgb(88, 140, 214));
        SetToolbarButton(btnLoadModel, ready, Color.FromArgb(70, 88, 110));
        SetToolbarButton(btnTrain, ready, Color.FromArgb(214, 126, 44));
        chkSubfolders.Enabled = canPredict;
        btnSaveResults.Enabled = !_busy && _results.Count > 0 && _model is not null;
        btnClearResults.Enabled = !_busy && _results.Count > 0;
    }

    /// <summary>
    /// Düz (flat) renkli butonlar pasifken de renkli göründüğü için pasif durumda griye çevrilir.
    /// </summary>
    private static void SetToolbarButton(Button button, bool enabled, Color activeColor)
    {
        button.Enabled = enabled;
        button.BackColor = enabled ? activeColor : Color.FromArgb(120, 130, 140);
    }

    private void SetStatus(string text)
    {
        lblStatus.Text = text;
    }

    private void ShowError(string message)
    {
        MessageBox.Show(this, message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
