using System.Globalization;
using System.Speech.Recognition;

namespace YMH219_SpeechApp;

/// <summary>
/// Speech-to-Text bölümü: mikrofondan alınan konuşmayı System.Speech tanıma motoru ile
/// metne dönüştürür, sonucu metin alanına ekler ve zaman damgasıyla listeler.
/// </summary>
public partial class SpeechToTextPanel : UserControl
{
    private SpeechRecognitionEngine? _engine;
    private readonly List<RecognizerInfo> _recognizers = new();

    /// <summary>Aktif işlem değiştiğinde ana forma bilgi verir (metin, renk).</summary>
    public event Action<string, Color>? StatusChanged;

    public SpeechToTextPanel()
    {
        InitializeComponent();
        if (!DesignMode)
        {
            LoadRecognizers();
        }
        UpdateUi(SttState.Ready);
    }

    private enum SttState { Ready, Listening, Stopping, Stopped, Unavailable }

    /// <summary>Sistemde yüklü konuşma tanıma dillerini listeler.</summary>
    private void LoadRecognizers()
    {
        try
        {
            foreach (RecognizerInfo info in SpeechRecognitionEngine.InstalledRecognizers())
            {
                _recognizers.Add(info);
                cmbLanguage.Items.Add($"{info.Culture.DisplayName} ({info.Culture.Name})");
            }
        }
        catch (Exception ex)
        {
            ShowError("Konuşma tanıma servisine erişilemedi:\n" + ex.Message);
        }

        if (_recognizers.Count == 0)
        {
            ShowError("Sistemde yüklü bir konuşma tanıma motoru bulunamadı.\n\n" +
                      "Windows Ayarlar > Saat ve dil > Konuşma bölümünden bir konuşma dili yükleyin.");
            return;
        }

        // Mümkünse sistemin dilini, değilse ilk motoru seç
        int index = _recognizers.FindIndex(r => r.Culture.Equals(CultureInfo.CurrentUICulture));
        cmbLanguage.SelectedIndex = index >= 0 ? index : 0;
    }

    private void btnListen_Click(object? sender, EventArgs e)
    {
        if (cmbLanguage.SelectedIndex < 0)
        {
            ShowError("Konuşma tanıma kullanılamıyor: yüklü bir tanıma dili yok.");
            return;
        }

        try
        {
            _engine = new SpeechRecognitionEngine(_recognizers[cmbLanguage.SelectedIndex]);
            _engine.LoadGrammar(new DictationGrammar());
            _engine.SpeechRecognized += Engine_SpeechRecognized;
            _engine.SpeechHypothesized += Engine_SpeechHypothesized;
            _engine.AudioLevelUpdated += Engine_AudioLevelUpdated;
            _engine.RecognizeCompleted += Engine_RecognizeCompleted;

            // Mikrofon yoksa burada InvalidOperationException fırlatılır
            _engine.SetInputToDefaultAudioDevice();
            _engine.RecognizeAsync(RecognizeMode.Multiple);
            UpdateUi(SttState.Listening);
        }
        catch (InvalidOperationException ex)
        {
            DisposeEngine();
            ShowError("Mikrofona erişilemedi.\n\n" +
                      "Bir mikrofonun bağlı olduğundan ve Windows Gizlilik > Mikrofon ayarlarında " +
                      "masaüstü uygulamalarına izin verildiğinden emin olun.\n\nAyrıntı: " + ex.Message);
            UpdateUi(SttState.Ready);
        }
        catch (Exception ex)
        {
            DisposeEngine();
            ShowError("Konuşma tanıma başlatılamadı:\n" + ex.Message);
            UpdateUi(SttState.Ready);
        }
    }

    private void btnStopListen_Click(object? sender, EventArgs e) => StopListening();

    private void btnClear_Click(object? sender, EventArgs e)
    {
        rtbResult.Clear();
        lstHistory.Items.Clear();
        lblHypothesis.Text = "";
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        if (rtbResult.TextLength == 0)
        {
            MessageBox.Show("Kaydedilecek metin yok.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = $"konusma_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            File.WriteAllText(dialog.FileName, rtbResult.Text, System.Text.Encoding.UTF8);
            MessageBox.Show("Metin kaydedildi:\n" + dialog.FileName, "Kaydedildi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            ShowError("Dosya kaydedilemedi:\n" + ex.Message);
        }
    }

    private void StopListening()
    {
        if (_engine is null) return;
        try
        {
            // O an söylenen cümleyi tamamlayıp durur; bitince RecognizeCompleted tetiklenir
            _engine.RecognizeAsyncStop();
            UpdateUi(SttState.Stopping);
        }
        catch (Exception ex)
        {
            DisposeEngine();
            UpdateUi(SttState.Stopped);
            ShowError("Dinleme durdurulurken hata:\n" + ex.Message);
        }
    }

    private void Engine_SpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
    {
        string text = e.Result.Text;
        float confidence = e.Result.Confidence;
        RunOnUi(() =>
        {
            if (rtbResult.TextLength > 0) rtbResult.AppendText(" ");
            rtbResult.AppendText(text);
            rtbResult.ScrollToCaret();

            lstHistory.Items.Insert(0, $"[{DateTime.Now:HH:mm:ss}] {text}  (güven: %{confidence * 100:0})");
            lblHypothesis.Text = "";
        });
    }

    private void Engine_SpeechHypothesized(object? sender, SpeechHypothesizedEventArgs e)
    {
        string text = e.Result.Text;
        RunOnUi(() => lblHypothesis.Text = "Algılanıyor: " + text);
    }

    private void Engine_AudioLevelUpdated(object? sender, AudioLevelUpdatedEventArgs e)
    {
        int level = Math.Clamp(e.AudioLevel, 0, 100);
        RunOnUi(() => prgLevel.Value = level);
    }

    private void Engine_RecognizeCompleted(object? sender, RecognizeCompletedEventArgs e)
    {
        Exception? error = e.Error;
        RunOnUi(() =>
        {
            DisposeEngine();
            prgLevel.Value = 0;
            lblHypothesis.Text = "";
            UpdateUi(SttState.Stopped);
            if (error is not null)
            {
                ShowError("Konuşma tanıma beklenmedik şekilde sonlandı (mikrofon çıkarılmış olabilir):\n" +
                          error.Message);
            }
        });
    }

    private void UpdateUi(SttState state)
    {
        if (_recognizers.Count == 0 && !DesignMode) state = SttState.Unavailable;

        bool active = state is SttState.Listening or SttState.Stopping;
        btnListen.Enabled = !active && state != SttState.Unavailable;
        btnStopListen.Enabled = state == SttState.Listening;
        cmbLanguage.Enabled = !active && state != SttState.Unavailable;

        (string text, Color color) = state switch
        {
            SttState.Listening => ("Dinleniyor... (konuşabilirsiniz)", Color.LightGreen),
            SttState.Stopping => ("Durduruluyor...", Color.Khaki),
            SttState.Stopped => ("Durduruldu", Color.LightSalmon),
            SttState.Unavailable => ("Kullanılamıyor", Color.LightGray),
            _ => ("Hazır", SystemColors.Control)
        };
        lblState.Text = "Durum: " + text;
        lblState.BackColor = color;
        StatusChanged?.Invoke(text, color);
    }

    private void RunOnUi(Action action)
    {
        if (IsDisposed || !IsHandleCreated) return;
        if (InvokeRequired) BeginInvoke(action);
        else action();
    }

    private static void ShowError(string message) =>
        MessageBox.Show(message, "Speech-to-Text Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);

    private void DisposeEngine()
    {
        if (_engine is null) return;
        _engine.SpeechRecognized -= Engine_SpeechRecognized;
        _engine.SpeechHypothesized -= Engine_SpeechHypothesized;
        _engine.AudioLevelUpdated -= Engine_AudioLevelUpdated;
        _engine.RecognizeCompleted -= Engine_RecognizeCompleted;
        try { _engine.RecognizeAsyncCancel(); } catch { /* zaten durmuş olabilir */ }
        _engine.Dispose();
        _engine = null;
    }
}
