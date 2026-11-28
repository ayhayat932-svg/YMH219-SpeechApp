namespace YMH219_SpeechApp;

/// <summary>
/// Ana pencere: solda Text-to-Speech, sağda Speech-to-Text bölümü bulunur.
/// Alt kısımdaki durum çubuğu her iki bölümde o anda hangi işlemin aktif olduğunu gösterir.
/// </summary>
public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
        SetTtsStatus("Hazır", SystemColors.Control);
        SetSttStatus("Hazır", SystemColors.Control);
    }

    private void ttsPanel_StatusChanged(string text, Color color) => SetTtsStatus(text, color);

    private void sttPanel_StatusChanged(string text, Color color) => SetSttStatus(text, color);

    private void SetTtsStatus(string text, Color color)
    {
        lblTtsStatus.Text = "🔊 Text-to-Speech: " + text;
        lblTtsStatus.BackColor = color;
    }

    private void SetSttStatus(string text, Color color)
    {
        lblSttStatus.Text = "🎤 Speech-to-Text: " + text;
        lblSttStatus.BackColor = color;
    }
}
