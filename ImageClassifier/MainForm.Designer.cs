namespace ImageClassifier;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
            _batchCancellation?.Dispose();
            picPreview.Image?.Dispose();
            _model?.Dispose();
            _featurizer?.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        pnlToolbar = new Panel();
        btnSelectImage = new Button();
        btnSelectFolder = new Button();
        chkSubfolders = new CheckBox();
        btnStopBatch = new Button();
        btnLoadModel = new Button();
        btnTrain = new Button();
        picPreview = new PictureBox();
        lblFile = new Label();
        grpPrediction = new GroupBox();
        lblPredictedCaption = new Label();
        lblPredicted = new Label();
        lblConfidence = new Label();
        lblScoresCaption = new Label();
        scoreChart = new UI.ScoreChart();
        grpResults = new GroupBox();
        lvResults = new ListView();
        colNo = new ColumnHeader();
        colTime = new ColumnHeader();
        colFile = new ColumnHeader();
        colPredicted = new ColumnHeader();
        colConfidence = new ColumnHeader();
        colExpected = new ColumnHeader();
        colOutcome = new ColumnHeader();
        prgBatch = new ProgressBar();
        lblBatchSummary = new Label();
        btnClearResults = new Button();
        btnSaveResults = new Button();
        statusStrip = new StatusStrip();
        lblModel = new ToolStripStatusLabel();
        lblStatus = new ToolStripStatusLabel();
        pnlToolbar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picPreview).BeginInit();
        grpPrediction.SuspendLayout();
        grpResults.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();
        //
        // pnlToolbar
        //
        pnlToolbar.BackColor = Color.FromArgb(36, 52, 71);
        pnlToolbar.Controls.Add(btnSelectImage);
        pnlToolbar.Controls.Add(btnSelectFolder);
        pnlToolbar.Controls.Add(chkSubfolders);
        pnlToolbar.Controls.Add(btnStopBatch);
        pnlToolbar.Controls.Add(btnLoadModel);
        pnlToolbar.Controls.Add(btnTrain);
        pnlToolbar.Dock = DockStyle.Top;
        pnlToolbar.Location = new Point(0, 0);
        pnlToolbar.Name = "pnlToolbar";
        pnlToolbar.Size = new Size(1120, 56);
        pnlToolbar.TabIndex = 0;
        //
        // btnSelectImage
        //
        btnSelectImage.BackColor = Color.FromArgb(46, 160, 67);
        btnSelectImage.FlatAppearance.BorderSize = 0;
        btnSelectImage.FlatStyle = FlatStyle.Flat;
        btnSelectImage.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        btnSelectImage.ForeColor = Color.White;
        btnSelectImage.Location = new Point(12, 10);
        btnSelectImage.Name = "btnSelectImage";
        btnSelectImage.Size = new Size(150, 36);
        btnSelectImage.TabIndex = 0;
        btnSelectImage.Text = "Görüntü Seç...";
        btnSelectImage.UseVisualStyleBackColor = false;
        btnSelectImage.Click += btnSelectImage_Click;
        //
        // btnSelectFolder
        //
        btnSelectFolder.BackColor = Color.FromArgb(88, 140, 214);
        btnSelectFolder.FlatAppearance.BorderSize = 0;
        btnSelectFolder.FlatStyle = FlatStyle.Flat;
        btnSelectFolder.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        btnSelectFolder.ForeColor = Color.White;
        btnSelectFolder.Location = new Point(172, 10);
        btnSelectFolder.Name = "btnSelectFolder";
        btnSelectFolder.Size = new Size(224, 36);
        btnSelectFolder.TabIndex = 1;
        btnSelectFolder.Text = "Klasör Seç (Toplu Tahmin)...";
        btnSelectFolder.UseVisualStyleBackColor = false;
        btnSelectFolder.Click += btnSelectFolder_Click;
        //
        // chkSubfolders
        //
        chkSubfolders.AutoSize = true;
        chkSubfolders.Checked = true;
        chkSubfolders.CheckState = CheckState.Checked;
        chkSubfolders.ForeColor = Color.White;
        chkSubfolders.Location = new Point(408, 19);
        chkSubfolders.Name = "chkSubfolders";
        chkSubfolders.Size = new Size(130, 19);
        chkSubfolders.TabIndex = 2;
        chkSubfolders.Text = "Alt klasörler dahil";
        chkSubfolders.UseVisualStyleBackColor = true;
        //
        // btnStopBatch
        //
        btnStopBatch.BackColor = Color.FromArgb(120, 130, 140);
        btnStopBatch.Enabled = false;
        btnStopBatch.FlatAppearance.BorderSize = 0;
        btnStopBatch.FlatStyle = FlatStyle.Flat;
        btnStopBatch.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        btnStopBatch.ForeColor = Color.White;
        btnStopBatch.Location = new Point(548, 10);
        btnStopBatch.Name = "btnStopBatch";
        btnStopBatch.Size = new Size(90, 36);
        btnStopBatch.TabIndex = 3;
        btnStopBatch.Text = "Durdur";
        btnStopBatch.UseVisualStyleBackColor = false;
        btnStopBatch.Click += btnStopBatch_Click;
        //
        // btnLoadModel
        //
        btnLoadModel.BackColor = Color.FromArgb(70, 88, 110);
        btnLoadModel.FlatAppearance.BorderSize = 0;
        btnLoadModel.FlatStyle = FlatStyle.Flat;
        btnLoadModel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        btnLoadModel.ForeColor = Color.White;
        btnLoadModel.Location = new Point(828, 10);
        btnLoadModel.Name = "btnLoadModel";
        btnLoadModel.Size = new Size(136, 36);
        btnLoadModel.TabIndex = 4;
        btnLoadModel.Text = "Model Yükle...";
        btnLoadModel.UseVisualStyleBackColor = false;
        btnLoadModel.Click += btnLoadModel_Click;
        //
        // btnTrain
        //
        btnTrain.BackColor = Color.FromArgb(214, 126, 44);
        btnTrain.FlatAppearance.BorderSize = 0;
        btnTrain.FlatStyle = FlatStyle.Flat;
        btnTrain.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        btnTrain.ForeColor = Color.White;
        btnTrain.Location = new Point(972, 10);
        btnTrain.Name = "btnTrain";
        btnTrain.Size = new Size(136, 36);
        btnTrain.TabIndex = 5;
        btnTrain.Text = "Modeli Eğit...";
        btnTrain.UseVisualStyleBackColor = false;
        btnTrain.Click += btnTrain_Click;
        //
        // picPreview
        //
        picPreview.BackColor = Color.FromArgb(245, 247, 250);
        picPreview.BorderStyle = BorderStyle.FixedSingle;
        picPreview.Location = new Point(12, 68);
        picPreview.Name = "picPreview";
        picPreview.Size = new Size(500, 380);
        picPreview.SizeMode = PictureBoxSizeMode.Zoom;
        picPreview.TabIndex = 1;
        picPreview.TabStop = false;
        //
        // lblFile
        //
        lblFile.AutoEllipsis = true;
        lblFile.ForeColor = Color.DimGray;
        lblFile.Location = new Point(12, 452);
        lblFile.Name = "lblFile";
        lblFile.Size = new Size(500, 20);
        lblFile.TabIndex = 2;
        lblFile.Text = "Bir görüntü seçin veya pencereye sürükleyip bırakın.";
        //
        // grpPrediction
        //
        grpPrediction.Controls.Add(lblPredictedCaption);
        grpPrediction.Controls.Add(lblPredicted);
        grpPrediction.Controls.Add(lblConfidence);
        grpPrediction.Controls.Add(lblScoresCaption);
        grpPrediction.Controls.Add(scoreChart);
        grpPrediction.Location = new Point(524, 62);
        grpPrediction.Name = "grpPrediction";
        grpPrediction.Size = new Size(584, 410);
        grpPrediction.TabIndex = 3;
        grpPrediction.TabStop = false;
        grpPrediction.Text = "Tahmin Sonucu";
        //
        // lblPredictedCaption
        //
        lblPredictedCaption.AutoSize = true;
        lblPredictedCaption.ForeColor = Color.DimGray;
        lblPredictedCaption.Location = new Point(16, 26);
        lblPredictedCaption.Name = "lblPredictedCaption";
        lblPredictedCaption.Size = new Size(130, 15);
        lblPredictedCaption.TabIndex = 0;
        lblPredictedCaption.Text = "Tahmin edilen kategori";
        //
        // lblPredicted
        //
        lblPredicted.AutoEllipsis = true;
        lblPredicted.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold);
        lblPredicted.ForeColor = Color.FromArgb(36, 52, 71);
        lblPredicted.Location = new Point(12, 42);
        lblPredicted.Name = "lblPredicted";
        lblPredicted.Size = new Size(556, 52);
        lblPredicted.TabIndex = 1;
        lblPredicted.Text = "—";
        //
        // lblConfidence
        //
        lblConfidence.AutoEllipsis = true;
        lblConfidence.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblConfidence.ForeColor = Color.DimGray;
        lblConfidence.Location = new Point(16, 96);
        lblConfidence.Name = "lblConfidence";
        lblConfidence.Size = new Size(552, 44);
        lblConfidence.TabIndex = 2;
        lblConfidence.Text = "Güven skoru: —";
        //
        // lblScoresCaption
        //
        lblScoresCaption.AutoSize = true;
        lblScoresCaption.ForeColor = Color.DimGray;
        lblScoresCaption.Location = new Point(16, 146);
        lblScoresCaption.Name = "lblScoresCaption";
        lblScoresCaption.Size = new Size(190, 15);
        lblScoresCaption.TabIndex = 3;
        lblScoresCaption.Text = "Tüm kategorilerin güven skorları";
        //
        // scoreChart
        //
        scoreChart.BackColor = Color.White;
        scoreChart.Font = new Font("Segoe UI", 10.5F);
        scoreChart.Location = new Point(16, 166);
        scoreChart.Name = "scoreChart";
        scoreChart.Size = new Size(552, 232);
        scoreChart.TabIndex = 4;
        //
        // grpResults
        //
        grpResults.Controls.Add(lvResults);
        grpResults.Controls.Add(prgBatch);
        grpResults.Controls.Add(lblBatchSummary);
        grpResults.Controls.Add(btnClearResults);
        grpResults.Controls.Add(btnSaveResults);
        grpResults.Location = new Point(12, 478);
        grpResults.Name = "grpResults";
        grpResults.Size = new Size(1096, 212);
        grpResults.TabIndex = 4;
        grpResults.TabStop = false;
        grpResults.Text = "Tahmin Listesi (satıra tıklayınca görüntü ve skorlar gösterilir)";
        //
        // lvResults
        //
        lvResults.Columns.AddRange(new ColumnHeader[] { colNo, colTime, colFile, colPredicted, colConfidence, colExpected, colOutcome });
        lvResults.FullRowSelect = true;
        lvResults.GridLines = true;
        lvResults.Location = new Point(10, 22);
        lvResults.MultiSelect = false;
        lvResults.Name = "lvResults";
        lvResults.Size = new Size(1076, 146);
        lvResults.TabIndex = 0;
        lvResults.UseCompatibleStateImageBehavior = false;
        lvResults.View = View.Details;
        lvResults.SelectedIndexChanged += lvResults_SelectedIndexChanged;
        //
        // colNo
        //
        colNo.Text = "#";
        colNo.Width = 44;
        //
        // colTime
        //
        colTime.Text = "Saat";
        colTime.Width = 76;
        //
        // colFile
        //
        colFile.Text = "Dosya";
        colFile.Width = 420;
        //
        // colPredicted
        //
        colPredicted.Text = "Tahmin";
        colPredicted.Width = 150;
        //
        // colConfidence
        //
        colConfidence.Text = "Güven";
        colConfidence.TextAlign = HorizontalAlignment.Right;
        colConfidence.Width = 80;
        //
        // colExpected
        //
        colExpected.Text = "Beklenen (klasör)";
        colExpected.Width = 150;
        //
        // colOutcome
        //
        colOutcome.Text = "Sonuç";
        colOutcome.Width = 130;
        //
        // prgBatch
        //
        prgBatch.Location = new Point(10, 178);
        prgBatch.Name = "prgBatch";
        prgBatch.Size = new Size(220, 22);
        prgBatch.TabIndex = 1;
        //
        // lblBatchSummary
        //
        lblBatchSummary.AutoEllipsis = true;
        lblBatchSummary.Location = new Point(240, 181);
        lblBatchSummary.Name = "lblBatchSummary";
        lblBatchSummary.Size = new Size(520, 18);
        lblBatchSummary.TabIndex = 2;
        lblBatchSummary.Text = "Henüz tahmin yok.";
        //
        // btnClearResults
        //
        btnClearResults.Location = new Point(770, 174);
        btnClearResults.Name = "btnClearResults";
        btnClearResults.Size = new Size(120, 30);
        btnClearResults.TabIndex = 3;
        btnClearResults.Text = "Listeyi Temizle";
        btnClearResults.UseVisualStyleBackColor = true;
        btnClearResults.Click += btnClearResults_Click;
        //
        // btnSaveResults
        //
        btnSaveResults.Location = new Point(898, 174);
        btnSaveResults.Name = "btnSaveResults";
        btnSaveResults.Size = new Size(188, 30);
        btnSaveResults.TabIndex = 4;
        btnSaveResults.Text = "Sonuçları Dosyaya Kaydet...";
        btnSaveResults.UseVisualStyleBackColor = true;
        btnSaveResults.Click += btnSaveResults_Click;
        //
        // statusStrip
        //
        statusStrip.Items.AddRange(new ToolStripItem[] { lblModel, lblStatus });
        statusStrip.Location = new Point(0, 698);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(1120, 22);
        statusStrip.SizingGrip = false;
        statusStrip.TabIndex = 5;
        //
        // lblModel
        //
        lblModel.Name = "lblModel";
        lblModel.Size = new Size(1000, 17);
        lblModel.Spring = true;
        lblModel.Text = "Model: yükleniyor...";
        lblModel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblStatus
        //
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(39, 17);
        lblStatus.Text = "Hazır";
        //
        // MainForm
        //
        AllowDrop = true;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1120, 720);
        Controls.Add(grpResults);
        Controls.Add(grpPrediction);
        Controls.Add(lblFile);
        Controls.Add(picPreview);
        Controls.Add(pnlToolbar);
        Controls.Add(statusStrip);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 — ML.NET ile Görüntü Sınıflandırma";
        FormClosing += MainForm_FormClosing;
        Shown += MainForm_Shown;
        DragDrop += MainForm_DragDrop;
        DragEnter += MainForm_DragEnter;
        pnlToolbar.ResumeLayout(false);
        pnlToolbar.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)picPreview).EndInit();
        grpPrediction.ResumeLayout(false);
        grpPrediction.PerformLayout();
        grpResults.ResumeLayout(false);
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlToolbar;
    private Button btnSelectImage;
    private Button btnSelectFolder;
    private CheckBox chkSubfolders;
    private Button btnStopBatch;
    private Button btnLoadModel;
    private Button btnTrain;
    private PictureBox picPreview;
    private Label lblFile;
    private GroupBox grpPrediction;
    private Label lblPredictedCaption;
    private Label lblPredicted;
    private Label lblConfidence;
    private Label lblScoresCaption;
    private UI.ScoreChart scoreChart;
    private GroupBox grpResults;
    private ListView lvResults;
    private ColumnHeader colNo;
    private ColumnHeader colTime;
    private ColumnHeader colFile;
    private ColumnHeader colPredicted;
    private ColumnHeader colConfidence;
    private ColumnHeader colExpected;
    private ColumnHeader colOutcome;
    private ProgressBar prgBatch;
    private Label lblBatchSummary;
    private Button btnClearResults;
    private Button btnSaveResults;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblModel;
    private ToolStripStatusLabel lblStatus;
}
