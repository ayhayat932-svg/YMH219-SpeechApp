namespace YMH219_SpeechApp;

partial class TextToSpeechPanel
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            DisposeSynthesizer();
            components?.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Component Designer generated code

    private void InitializeComponent()
    {
        layout = new TableLayoutPanel();
        flowOptions = new FlowLayoutPanel();
        lblVoice = new Label();
        cmbVoice = new ComboBox();
        lblRate = new Label();
        trkRate = new TrackBar();
        lblRateValue = new Label();
        rtbText = new RichTextBox();
        flowButtons = new FlowLayoutPanel();
        btnSpeak = new Button();
        btnPause = new Button();
        btnStop = new Button();
        btnClear = new Button();
        lblState = new Label();
        layout.SuspendLayout();
        flowOptions.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)trkRate).BeginInit();
        flowButtons.SuspendLayout();
        SuspendLayout();
        //
        // layout
        //
        layout.ColumnCount = 1;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.Controls.Add(flowOptions, 0, 0);
        layout.Controls.Add(rtbText, 0, 1);
        layout.Controls.Add(flowButtons, 0, 2);
        layout.Controls.Add(lblState, 0, 3);
        layout.Dock = DockStyle.Fill;
        layout.Name = "layout";
        layout.RowCount = 4;
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        //
        // flowOptions
        //
        flowOptions.AutoSize = true;
        flowOptions.Controls.Add(lblVoice);
        flowOptions.Controls.Add(cmbVoice);
        flowOptions.Controls.Add(lblRate);
        flowOptions.Controls.Add(trkRate);
        flowOptions.Controls.Add(lblRateValue);
        flowOptions.Dock = DockStyle.Fill;
        flowOptions.Name = "flowOptions";
        flowOptions.WrapContents = false;
        //
        // lblVoice
        //
        lblVoice.AutoSize = true;
        lblVoice.Margin = new Padding(3, 12, 3, 0);
        lblVoice.Name = "lblVoice";
        lblVoice.Text = "Ses:";
        //
        // cmbVoice
        //
        cmbVoice.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbVoice.Margin = new Padding(3, 8, 12, 3);
        cmbVoice.Name = "cmbVoice";
        cmbVoice.Size = new Size(180, 25);
        //
        // lblRate
        //
        lblRate.AutoSize = true;
        lblRate.Margin = new Padding(3, 12, 3, 0);
        lblRate.Name = "lblRate";
        lblRate.Text = "Hız:";
        //
        // trkRate
        //
        trkRate.LargeChange = 2;
        trkRate.Maximum = 10;
        trkRate.Minimum = -10;
        trkRate.Name = "trkRate";
        trkRate.Size = new Size(140, 45);
        trkRate.TickFrequency = 2;
        trkRate.ValueChanged += trkRate_ValueChanged;
        //
        // lblRateValue
        //
        lblRateValue.AutoSize = true;
        lblRateValue.Margin = new Padding(3, 12, 3, 0);
        lblRateValue.Name = "lblRateValue";
        lblRateValue.Text = "0";
        //
        // rtbText
        //
        rtbText.Dock = DockStyle.Fill;
        rtbText.Font = new Font("Segoe UI", 11F);
        rtbText.Name = "rtbText";
        rtbText.TabIndex = 0;
        rtbText.Text = "";
        //
        // flowButtons
        //
        flowButtons.AutoSize = true;
        flowButtons.Controls.Add(btnSpeak);
        flowButtons.Controls.Add(btnPause);
        flowButtons.Controls.Add(btnStop);
        flowButtons.Controls.Add(btnClear);
        flowButtons.Dock = DockStyle.Fill;
        flowButtons.Name = "flowButtons";
        flowButtons.WrapContents = false;
        //
        // btnSpeak
        //
        btnSpeak.Name = "btnSpeak";
        btnSpeak.Size = new Size(100, 34);
        btnSpeak.Text = "▶ Başlat";
        btnSpeak.Click += btnSpeak_Click;
        //
        // btnPause
        //
        btnPause.Name = "btnPause";
        btnPause.Size = new Size(100, 34);
        btnPause.Text = "⏸ Duraklat";
        btnPause.Click += btnPause_Click;
        //
        // btnStop
        //
        btnStop.Name = "btnStop";
        btnStop.Size = new Size(100, 34);
        btnStop.Text = "⏹ Durdur";
        btnStop.Click += btnStop_Click;
        //
        // btnClear
        //
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(100, 34);
        btnClear.Text = "🗑 Temizle";
        btnClear.Click += btnClear_Click;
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
        // TextToSpeechPanel
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(layout);
        Font = new Font("Segoe UI", 9.75F);
        Name = "TextToSpeechPanel";
        Size = new Size(520, 480);
        layout.ResumeLayout(false);
        layout.PerformLayout();
        flowOptions.ResumeLayout(false);
        flowOptions.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)trkRate).EndInit();
        flowButtons.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel layout;
    private FlowLayoutPanel flowOptions;
    private Label lblVoice;
    private ComboBox cmbVoice;
    private Label lblRate;
    private TrackBar trkRate;
    private Label lblRateValue;
    private RichTextBox rtbText;
    private FlowLayoutPanel flowButtons;
    private Button btnSpeak;
    private Button btnPause;
    private Button btnStop;
    private Button btnClear;
    private Label lblState;
}
