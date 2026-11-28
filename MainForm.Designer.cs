namespace YMH219_SpeechApp;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        layoutMain = new TableLayoutPanel();
        grpTts = new GroupBox();
        grpStt = new GroupBox();
        ttsPanel = new TextToSpeechPanel();
        sttPanel = new SpeechToTextPanel();
        statusStrip = new StatusStrip();
        lblTtsStatus = new ToolStripStatusLabel();
        lblSttStatus = new ToolStripStatusLabel();
        layoutMain.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();
        //
        // layoutMain
        //
        layoutMain.ColumnCount = 2;
        layoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        layoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        layoutMain.Controls.Add(grpTts, 0, 0);
        layoutMain.Controls.Add(grpStt, 1, 0);
        layoutMain.Dock = DockStyle.Fill;
        layoutMain.Name = "layoutMain";
        layoutMain.Padding = new Padding(6);
        layoutMain.RowCount = 1;
        layoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutMain.TabIndex = 0;
        //
        // grpTts
        //
        grpTts.Controls.Add(ttsPanel);
        grpTts.Dock = DockStyle.Fill;
        grpTts.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpTts.Name = "grpTts";
        grpTts.Padding = new Padding(8);
        grpTts.TabIndex = 0;
        grpTts.TabStop = false;
        grpTts.Text = "Text-to-Speech (Metni Sesli Oku)";
        //
        // ttsPanel
        //
        ttsPanel.Dock = DockStyle.Fill;
        ttsPanel.Font = new Font("Segoe UI", 9.75F);
        ttsPanel.Name = "ttsPanel";
        ttsPanel.StatusChanged += ttsPanel_StatusChanged;
        //
        // grpStt
        //
        grpStt.Controls.Add(sttPanel);
        grpStt.Dock = DockStyle.Fill;
        grpStt.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grpStt.Name = "grpStt";
        grpStt.Padding = new Padding(8);
        grpStt.TabIndex = 1;
        grpStt.TabStop = false;
        grpStt.Text = "Speech-to-Text (Konuşmayı Metne Dönüştür)";
        //
        // sttPanel
        //
        sttPanel.Dock = DockStyle.Fill;
        sttPanel.Font = new Font("Segoe UI", 9.75F);
        sttPanel.Name = "sttPanel";
        sttPanel.StatusChanged += sttPanel_StatusChanged;
        //
        // statusStrip
        //
        statusStrip.Items.AddRange(new ToolStripItem[] { lblTtsStatus, lblSttStatus });
        statusStrip.Name = "statusStrip";
        statusStrip.TabIndex = 1;
        //
        // lblTtsStatus
        //
        lblTtsStatus.BorderSides = ToolStripStatusLabelBorderSides.Right;
        lblTtsStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblTtsStatus.Name = "lblTtsStatus";
        lblTtsStatus.Spring = true;
        lblTtsStatus.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblSttStatus
        //
        lblSttStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblSttStatus.Name = "lblSttStatus";
        lblSttStatus.Spring = true;
        lblSttStatus.TextAlign = ContentAlignment.MiddleLeft;
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1150, 640);
        Controls.Add(layoutMain);
        Controls.Add(statusStrip);
        MinimumSize = new Size(1000, 560);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 Speech App - Konuşma / Metin Dönüştürücü";
        layoutMain.ResumeLayout(false);
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TableLayoutPanel layoutMain;
    private GroupBox grpTts;
    private GroupBox grpStt;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblTtsStatus;
    private ToolStripStatusLabel lblSttStatus;
    private TextToSpeechPanel ttsPanel;
    private SpeechToTextPanel sttPanel;
}
