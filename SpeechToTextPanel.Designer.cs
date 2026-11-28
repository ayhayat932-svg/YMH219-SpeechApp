namespace YMH219_SpeechApp;

partial class SpeechToTextPanel
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            DisposeEngine();
            components?.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Component Designer generated code

    private void InitializeComponent()
    {
        layout = new TableLayoutPanel();
        flowOptions = new FlowLayoutPanel();
        lblLanguage = new Label();
        cmbLanguage = new ComboBox();
        lblLevel = new Label();
        prgLevel = new ProgressBar();
        rtbResult = new RichTextBox();
        lblHypothesis = new Label();
        flowButtons = new FlowLayoutPanel();
        btnListen = new Button();
        btnStopListen = new Button();
        btnClear = new Button();
        btnSave = new Button();
        lblHistory = new Label();
        lstHistory = new ListBox();
        lblState = new Label();
        layout.SuspendLayout();
        flowOptions.SuspendLayout();
        flowButtons.SuspendLayout();
        SuspendLayout();
        //
        // layout
        //
        layout.ColumnCount = 1;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.Controls.Add(flowOptions, 0, 0);
        layout.Controls.Add(rtbResult, 0, 1);
        layout.Controls.Add(lblHypothesis, 0, 2);
        layout.Controls.Add(flowButtons, 0, 3);
        layout.Controls.Add(lblHistory, 0, 4);
        layout.Controls.Add(lstHistory, 0, 5);
        layout.Controls.Add(lblState, 0, 6);
        layout.Dock = DockStyle.Fill;
        layout.Name = "layout";
        layout.RowCount = 7;
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        //
        // flowOptions
        //
        flowOptions.AutoSize = true;
        flowOptions.Controls.Add(lblLanguage);
        flowOptions.Controls.Add(cmbLanguage);
        flowOptions.Controls.Add(lblLevel);
        flowOptions.Controls.Add(prgLevel);
        flowOptions.Dock = DockStyle.Fill;
        flowOptions.Name = "flowOptions";
        flowOptions.WrapContents = false;
        //
        // lblLanguage
        //
        lblLanguage.AutoSize = true;
        lblLanguage.Margin = new Padding(3, 12, 3, 0);
        lblLanguage.Name = "lblLanguage";
        lblLanguage.Text = "Tanıma dili:";
        //
        // cmbLanguage
        //
        cmbLanguage.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbLanguage.Margin = new Padding(3, 8, 12, 3);
        cmbLanguage.Name = "cmbLanguage";
        cmbLanguage.Size = new Size(175, 25);
        //
        // lblLevel
        //
        lblLevel.AutoSize = true;
        lblLevel.Margin = new Padding(3, 12, 3, 0);
        lblLevel.Name = "lblLevel";
        lblLevel.Text = "Mikrofon:";
        //
        // prgLevel
        //
        prgLevel.Margin = new Padding(3, 11, 3, 3);
        prgLevel.Name = "prgLevel";
        prgLevel.Size = new Size(90, 18);
        //
        // rtbResult
        //
        rtbResult.Dock = DockStyle.Fill;
        rtbResult.Font = new Font("Segoe UI", 11F);
        rtbResult.Name = "rtbResult";
        rtbResult.Text = "";
        //
        // lblHypothesis
        //
        lblHypothesis.AutoSize = true;
        lblHypothesis.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic);
        lblHypothesis.ForeColor = Color.DimGray;
        lblHypothesis.Name = "lblHypothesis";
        lblHypothesis.Text = "";
        //
        // flowButtons
        //
        flowButtons.AutoSize = true;
        flowButtons.Controls.Add(btnListen);
        flowButtons.Controls.Add(btnStopListen);
        flowButtons.Controls.Add(btnClear);
        flowButtons.Controls.Add(btnSave);
        flowButtons.Dock = DockStyle.Fill;
        flowButtons.Name = "flowButtons";
        flowButtons.WrapContents = false;
        //
        // btnListen
        //
        btnListen.Name = "btnListen";
        btnListen.Size = new Size(100, 34);
        btnListen.Text = "🎤 Başlat";
        btnListen.Click += btnListen_Click;
        //
        // btnStopListen
        //
        btnStopListen.Name = "btnStopListen";
        btnStopListen.Size = new Size(100, 34);
        btnStopListen.Text = "⏹ Durdur";
        btnStopListen.Click += btnStopListen_Click;
        //
        // btnClear
        //
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(100, 34);
        btnClear.Text = "🗑 Temizle";
        btnClear.Click += btnClear_Click;
        //
        // btnSave
        //
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(100, 34);
        btnSave.Text = "💾 Kaydet";
        btnSave.Click += btnSave_Click;
        //
        // lblHistory
        //
        lblHistory.AutoSize = true;
        lblHistory.Margin = new Padding(3, 6, 3, 2);
        lblHistory.Name = "lblHistory";
        lblHistory.Text = "Tanıma geçmişi (zaman damgalı):";
        //
        // lstHistory
        //
        lstHistory.Dock = DockStyle.Fill;
        lstHistory.HorizontalScrollbar = true;
        lstHistory.IntegralHeight = false;
        lstHistory.Name = "lstHistory";
        //
        // lblState
        //
        lblState.Dock = DockStyle.Fill;
        lblState.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblState.Name = "lblState";
        lblState.Padding = new Padding(6);
        lblState.Size = new Size(100, 32);
        lblState.Text = "Durum: Hazır";
        lblState.TextAlign = ContentAlignment.MiddleLeft;
        //
        // SpeechToTextPanel
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(layout);
        Font = new Font("Segoe UI", 9.75F);
        Name = "SpeechToTextPanel";
        Size = new Size(520, 480);
        layout.ResumeLayout(false);
        layout.PerformLayout();
        flowOptions.ResumeLayout(false);
        flowOptions.PerformLayout();
        flowButtons.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel layout;
    private FlowLayoutPanel flowOptions;
    private Label lblLanguage;
    private ComboBox cmbLanguage;
    private Label lblLevel;
    private ProgressBar prgLevel;
    private RichTextBox rtbResult;
    private Label lblHypothesis;
    private FlowLayoutPanel flowButtons;
    private Button btnListen;
    private Button btnStopListen;
    private Button btnClear;
    private Button btnSave;
    private Label lblHistory;
    private ListBox lstHistory;
    private Label lblState;
}
