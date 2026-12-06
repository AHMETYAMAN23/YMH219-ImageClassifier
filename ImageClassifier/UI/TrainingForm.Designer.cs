namespace ImageClassifier.UI;

partial class TrainingForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
            _cancellation?.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblInfo = new Label();
        txtDataset = new TextBox();
        btnBrowse = new Button();
        lblTest = new Label();
        numTestPercent = new NumericUpDown();
        lvCategories = new ListView();
        colCategory = new ColumnHeader();
        colCount = new ColumnHeader();
        btnStart = new Button();
        btnCancel = new Button();
        prgTraining = new ProgressBar();
        lblProgress = new Label();
        txtLog = new TextBox();
        btnUseModel = new Button();
        btnClose = new Button();
        ((System.ComponentModel.ISupportInitialize)numTestPercent).BeginInit();
        SuspendLayout();
        //
        // lblInfo
        //
        lblInfo.Location = new Point(12, 9);
        lblInfo.Name = "lblInfo";
        lblInfo.Size = new Size(616, 38);
        lblInfo.TabIndex = 0;
        lblInfo.Text = "Veri seti klasöründe her kategori için görüntü içeren ayrı bir alt klasör olmalıdır (ör. Dataset\\Lale, Dataset\\Gül). Alt klasörün adı kategori etiketi olarak kullanılır.";
        //
        // txtDataset
        //
        txtDataset.Location = new Point(12, 54);
        txtDataset.Name = "txtDataset";
        txtDataset.ReadOnly = true;
        txtDataset.Size = new Size(500, 23);
        txtDataset.TabIndex = 1;
        //
        // btnBrowse
        //
        btnBrowse.Location = new Point(520, 52);
        btnBrowse.Name = "btnBrowse";
        btnBrowse.Size = new Size(108, 27);
        btnBrowse.TabIndex = 2;
        btnBrowse.Text = "Klasör Seç...";
        btnBrowse.UseVisualStyleBackColor = true;
        btnBrowse.Click += btnBrowse_Click;
        //
        // lblTest
        //
        lblTest.AutoSize = true;
        lblTest.Location = new Point(12, 92);
        lblTest.Name = "lblTest";
        lblTest.Size = new Size(260, 15);
        lblTest.TabIndex = 3;
        lblTest.Text = "Test için ayrılacak görüntü oranı (%):";
        //
        // numTestPercent
        //
        numTestPercent.Increment = new decimal(new int[] { 5, 0, 0, 0 });
        numTestPercent.Location = new Point(228, 89);
        numTestPercent.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
        numTestPercent.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
        numTestPercent.Name = "numTestPercent";
        numTestPercent.Size = new Size(60, 23);
        numTestPercent.TabIndex = 4;
        numTestPercent.Value = new decimal(new int[] { 20, 0, 0, 0 });
        //
        // lvCategories
        //
        lvCategories.Columns.AddRange(new ColumnHeader[] { colCategory, colCount });
        lvCategories.FullRowSelect = true;
        lvCategories.GridLines = true;
        lvCategories.Location = new Point(12, 120);
        lvCategories.Name = "lvCategories";
        lvCategories.Size = new Size(616, 132);
        lvCategories.TabIndex = 5;
        lvCategories.UseCompatibleStateImageBehavior = false;
        lvCategories.View = View.Details;
        //
        // colCategory
        //
        colCategory.Text = "Kategori (klasör adı)";
        colCategory.Width = 380;
        //
        // colCount
        //
        colCount.Text = "Görüntü sayısı";
        colCount.TextAlign = HorizontalAlignment.Right;
        colCount.Width = 200;
        //
        // btnStart
        //
        btnStart.BackColor = Color.FromArgb(214, 126, 44);
        btnStart.FlatAppearance.BorderSize = 0;
        btnStart.FlatStyle = FlatStyle.Flat;
        btnStart.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        btnStart.ForeColor = Color.White;
        btnStart.Location = new Point(12, 262);
        btnStart.Name = "btnStart";
        btnStart.Size = new Size(150, 34);
        btnStart.TabIndex = 6;
        btnStart.Text = "Eğitimi Başlat";
        btnStart.UseVisualStyleBackColor = false;
        btnStart.Click += btnStart_Click;
        //
        // btnCancel
        //
        btnCancel.Enabled = false;
        btnCancel.Location = new Point(170, 262);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(100, 34);
        btnCancel.TabIndex = 7;
        btnCancel.Text = "İptal Et";
        btnCancel.UseVisualStyleBackColor = true;
        btnCancel.Click += btnCancel_Click;
        //
        // prgTraining
        //
        prgTraining.Location = new Point(280, 266);
        prgTraining.Name = "prgTraining";
        prgTraining.Size = new Size(348, 26);
        prgTraining.TabIndex = 8;
        //
        // lblProgress
        //
        lblProgress.AutoEllipsis = true;
        lblProgress.Location = new Point(12, 304);
        lblProgress.Name = "lblProgress";
        lblProgress.Size = new Size(616, 18);
        lblProgress.TabIndex = 9;
        lblProgress.Text = "Veri seti klasörünü seçip eğitimi başlatın.";
        //
        // txtLog
        //
        txtLog.BackColor = Color.White;
        txtLog.Font = new Font("Consolas", 9F);
        txtLog.Location = new Point(12, 328);
        txtLog.Multiline = true;
        txtLog.Name = "txtLog";
        txtLog.ReadOnly = true;
        txtLog.ScrollBars = ScrollBars.Vertical;
        txtLog.Size = new Size(616, 184);
        txtLog.TabIndex = 10;
        //
        // btnUseModel
        //
        btnUseModel.BackColor = Color.FromArgb(120, 130, 140);
        btnUseModel.Enabled = false;
        btnUseModel.FlatAppearance.BorderSize = 0;
        btnUseModel.FlatStyle = FlatStyle.Flat;
        btnUseModel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        btnUseModel.ForeColor = Color.White;
        btnUseModel.Location = new Point(12, 522);
        btnUseModel.Name = "btnUseModel";
        btnUseModel.Size = new Size(230, 34);
        btnUseModel.TabIndex = 11;
        btnUseModel.Text = "Modeli Kaydet ve Kullan...";
        btnUseModel.UseVisualStyleBackColor = false;
        btnUseModel.Click += btnUseModel_Click;
        //
        // btnClose
        //
        btnClose.Location = new Point(528, 522);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(100, 34);
        btnClose.TabIndex = 12;
        btnClose.Text = "Kapat";
        btnClose.UseVisualStyleBackColor = true;
        btnClose.Click += btnClose_Click;
        //
        // TrainingForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(640, 568);
        Controls.Add(btnClose);
        Controls.Add(btnUseModel);
        Controls.Add(txtLog);
        Controls.Add(lblProgress);
        Controls.Add(prgTraining);
        Controls.Add(btnCancel);
        Controls.Add(btnStart);
        Controls.Add(lvCategories);
        Controls.Add(numTestPercent);
        Controls.Add(lblTest);
        Controls.Add(btnBrowse);
        Controls.Add(txtDataset);
        Controls.Add(lblInfo);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "TrainingForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Modeli Eğit — etiketli görüntü klasöründen";
        FormClosing += TrainingForm_FormClosing;
        ((System.ComponentModel.ISupportInitialize)numTestPercent).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblInfo;
    private TextBox txtDataset;
    private Button btnBrowse;
    private Label lblTest;
    private NumericUpDown numTestPercent;
    private ListView lvCategories;
    private ColumnHeader colCategory;
    private ColumnHeader colCount;
    private Button btnStart;
    private Button btnCancel;
    private ProgressBar prgTraining;
    private Label lblProgress;
    private TextBox txtLog;
    private Button btnUseModel;
    private Button btnClose;
}
