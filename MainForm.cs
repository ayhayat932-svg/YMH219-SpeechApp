namespace YMH219_SpeechApp;

/// <summary>
/// Ana pencere: solda Text-to-Speech, sağda Speech-to-Text bölümü bulunur.
/// Alt kısımdaki durum çubuğu o anda hangi işlemin aktif olduğunu gösterir.
/// </summary>
public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
        SetStatus("Hazır", SystemColors.Control);
    }

    /// <summary>Durum çubuğundaki aktif işlem bilgisini günceller.</summary>
    public void SetStatus(string text, Color color)
    {
        lblStatus.Text = "Aktif işlem: " + text;
        lblStatus.BackColor = color;
    }
}
