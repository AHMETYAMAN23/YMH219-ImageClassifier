using ImageClassifier.Models;
using ImageClassifier.Services;
using Microsoft.ML;

namespace ImageClassifier.UI;

/// <summary>
/// Eğitim penceresi: etiketli görüntü klasörünü seçme, kategorileri listeleme,
/// modeli arka planda eğitme, test doğruluğunu gösterme ve modeli kaydetme.
/// </summary>
public partial class TrainingForm : Form
{
    private readonly ModelTrainer _trainer;
    private CancellationTokenSource? _cancellation;
    private ClassifierModel? _candidate;
    private bool _training;

    public TrainingForm(MLContext mlContext, ImageFeaturizer featurizer)
    {
        InitializeComponent();
        _trainer = new ModelTrainer(mlContext, featurizer);

        string? defaultFolder = FindDefaultDataset();
        if (defaultFolder is not null)
        {
            SelectDataset(defaultFolder);
        }
    }

    /// <summary>Kullanıcının kaydedip kullanmayı seçtiği model (yoksa null).</summary>
    public ClassifierModel? TrainedModel { get; private set; }

    /// <summary>
    /// Depodaki "Dataset" klasörünü, uygulama klasöründen yukarı doğru arar (kolaylık için).
    /// </summary>
    private static string? FindDefaultDataset()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        for (int i = 0; i < 7 && directory is not null; i++, directory = directory.Parent)
        {
            string candidate = Path.Combine(directory.FullName, "Dataset");
            if (Directory.Exists(candidate))
            {
                return candidate;
            }
        }

        return null;
    }

    private void btnBrowse_Click(object? sender, EventArgs e)
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = "Kategori alt klasörlerini içeren veri seti klasörünü seçin",
            UseDescriptionForTitle = true,
        };

        if (Directory.Exists(txtDataset.Text))
        {
            dialog.SelectedPath = txtDataset.Text;
        }

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            SelectDataset(dialog.SelectedPath);
        }
    }

    private void SelectDataset(string folder)
    {
        txtDataset.Text = folder;
        lvCategories.Items.Clear();

        try
        {
            IReadOnlyList<DatasetCategory> categories = DatasetScanner.Scan(folder);
            foreach (DatasetCategory category in categories)
            {
                lvCategories.Items.Add(new ListViewItem(new[] { category.Label, category.Files.Count.ToString() }));
            }

            DatasetScanner.Validate(categories);
            lblProgress.ForeColor = SystemColors.ControlText;
            lblProgress.Text = $"{categories.Count} kategori, {categories.Sum(c => c.Files.Count)} görüntü bulundu. Eğitim başlatılabilir.";
        }
        catch (ClassifierException ex)
        {
            lblProgress.ForeColor = Color.Firebrick;
            lblProgress.Text = ex.Message;
        }
    }

    private async void btnStart_Click(object? sender, EventArgs e)
    {
        if (_training)
        {
            return;
        }

        var options = new TrainingOptions(txtDataset.Text, (double)numTestPercent.Value / 100.0);

        _cancellation?.Dispose();
        _cancellation = new CancellationTokenSource();
        CancellationToken token = _cancellation.Token;

        DiscardCandidate();
        SetTraining(true);
        prgTraining.Value = 0;
        txtLog.Clear();
        Log($"Eğitim başladı: {options.DatasetFolder}");
        Log($"Özellik çıkarıcı: {ImageFeaturizer.Description}");
        Log($"Eğitici: {ModelTrainer.TrainerName}");

        var progress = new Progress<TrainingProgress>(p =>
        {
            prgTraining.Maximum = Math.Max(1, p.Total);
            prgTraining.Value = Math.Clamp(p.Current, 0, prgTraining.Maximum);
            lblProgress.ForeColor = SystemColors.ControlText;
            lblProgress.Text = $"{p.Message}  ({p.Current}/{p.Total})";
        });

        try
        {
            _candidate = await Task.Run(() => _trainer.Train(options, progress, token));
            ShowReport(_candidate.Info);
        }
        catch (OperationCanceledException)
        {
            Log("Eğitim iptal edildi.");
            lblProgress.Text = "Eğitim iptal edildi.";
        }
        catch (ClassifierException ex)
        {
            Log("HATA: " + ex.Message);
            lblProgress.ForeColor = Color.Firebrick;
            lblProgress.Text = "Eğitim tamamlanamadı.";
            MessageBox.Show(this, ex.Message, "Eğitim hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetTraining(false);
        }
    }

    private void ShowReport(ModelInfo info)
    {
        Log(string.Empty);
        Log($"Eğitim tamamlandı ({info.TrainingSeconds:0.0} sn).");
        Log($"Eğitim görüntüsü: {info.TrainImageCount}   Test görüntüsü: {info.TestImageCount}");
        Log($"TEST DOĞRULUĞU: %{info.TestAccuracy * 100:0.0}");
        Log("Kategori bazında (test kümesi):");
        foreach (CategoryAccuracy category in info.Categories)
        {
            Log($"  {category.Label,-16} {category.Correct,3}/{category.TestCount,-3}  %{category.Accuracy * 100:0.0}");
        }

        Log($"Ortam: {info.Environment}");
        lblProgress.ForeColor = Color.FromArgb(46, 160, 67);
        lblProgress.Text = $"Eğitim tamamlandı — test doğruluğu %{info.TestAccuracy * 100:0.0}. Modeli kaydedip kullanabilirsiniz.";
    }

    private void btnCancel_Click(object? sender, EventArgs e)
    {
        _cancellation?.Cancel();
    }

    private void btnUseModel_Click(object? sender, EventArgs e)
    {
        if (_candidate is null)
        {
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Eğitilen modeli kaydet",
            Filter = "ML.NET modeli (*.zip)|*.zip",
            FileName = $"model-{DateTime.Now:yyyyMMdd-HHmm}.zip",
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _candidate.Save(dialog.FileName);
            TrainedModel = _candidate;
            _candidate = null;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (ClassifierException ex)
        {
            MessageBox.Show(this, ex.Message, "Model kaydedilemedi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnClose_Click(object? sender, EventArgs e)
    {
        Close();
    }

    private void TrainingForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_training)
        {
            // Eğitim sürerken pencere kapatılmaz; önce iptal istenir.
            _cancellation?.Cancel();
            e.Cancel = true;
            lblProgress.Text = "Eğitim iptal ediliyor, lütfen bekleyin...";
            return;
        }

        DiscardCandidate();
    }

    private void DiscardCandidate()
    {
        _candidate?.Dispose();
        _candidate = null;
    }

    private void SetTraining(bool training)
    {
        _training = training;
        btnStart.Enabled = !training;
        btnStart.BackColor = training ? Color.FromArgb(120, 130, 140) : Color.FromArgb(214, 126, 44);
        btnBrowse.Enabled = !training;
        numTestPercent.Enabled = !training;
        btnCancel.Enabled = training;
        btnClose.Enabled = !training;

        bool canUse = !training && _candidate is not null;
        btnUseModel.Enabled = canUse;
        btnUseModel.BackColor = canUse ? Color.FromArgb(46, 160, 67) : Color.FromArgb(120, 130, 140);
    }

    private void Log(string line)
    {
        txtLog.AppendText(line + Environment.NewLine);
    }
}
