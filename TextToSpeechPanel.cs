using System.Speech.Synthesis;

namespace YMH219_SpeechApp;

/// <summary>
/// Text-to-Speech bölümü: RichTextBox içindeki metni System.Speech ile sesli okur.
/// Başlat, Duraklat/Devam, Durdur ve Temizle işlevlerini içerir.
/// </summary>
public partial class TextToSpeechPanel : UserControl
{
    private SpeechSynthesizer? _synth;
    private bool _isPaused;

    /// <summary>Aktif işlem değiştiğinde ana forma bilgi verir (metin, renk).</summary>
    public event Action<string, Color>? StatusChanged;

    public TextToSpeechPanel()
    {
        InitializeComponent();
        if (!DesignMode)
        {
            InitializeSynthesizer();
        }
        UpdateUi(TtsState.Ready);
    }

    private enum TtsState { Ready, Speaking, Paused, Stopped, Unavailable }

    private void InitializeSynthesizer()
    {
        try
        {
            _synth = new SpeechSynthesizer();
            _synth.SetOutputToDefaultAudioDevice();
            _synth.SpeakProgress += Synth_SpeakProgress;
            _synth.SpeakCompleted += Synth_SpeakCompleted;

            foreach (InstalledVoice voice in _synth.GetInstalledVoices())
            {
                if (voice.Enabled && !string.IsNullOrEmpty(voice.VoiceInfo.Name))
                {
                    cmbVoice.Items.Add(voice.VoiceInfo.Name);
                }
            }

            if (cmbVoice.Items.Count == 0)
            {
                throw new InvalidOperationException("Sistemde yüklü bir ses (voice) bulunamadı.");
            }

            cmbVoice.SelectedItem = _synth.Voice.Name;
            if (cmbVoice.SelectedIndex < 0) cmbVoice.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            _synth?.Dispose();
            _synth = null;
            MessageBox.Show(
                "Konuşma sentezleyicisi başlatılamadı.\n\n" + ex.Message +
                "\n\nWindows ayarlarından bir metin okuma sesi yüklü olduğundan ve " +
                "hoparlörün bağlı olduğundan emin olun.",
                "Text-to-Speech Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnSpeak_Click(object? sender, EventArgs e)
    {
        if (_synth is null)
        {
            ShowError("Text-to-Speech kullanılamıyor: sistemde çalışan bir konuşma sentezleyicisi yok.");
            return;
        }

        string text = rtbText.Text;
        if (string.IsNullOrWhiteSpace(text))
        {
            MessageBox.Show("Okunacak metin yok. Lütfen önce metin alanına bir şeyler yazın.",
                "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            rtbText.Focus();
            return;
        }

        try
        {
            _synth.SpeakAsyncCancelAll();
            string? voiceName = cmbVoice.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(voiceName)) _synth.SelectVoice(voiceName);
            _synth.Rate = trkRate.Value;
            ClearHighlight();
            _isPaused = false;
            _synth.SpeakAsync(text);
            UpdateUi(TtsState.Speaking);
        }
        catch (Exception ex)
        {
            ShowError("Metin okunurken bir hata oluştu:\n" + ex.Message);
            UpdateUi(TtsState.Ready);
        }
    }

    private void btnPause_Click(object? sender, EventArgs e)
    {
        if (_synth is null) return;
        try
        {
            if (_isPaused)
            {
                _synth.Resume();
                _isPaused = false;
                UpdateUi(TtsState.Speaking);
            }
            else if (_synth.State == SynthesizerState.Speaking)
            {
                _synth.Pause();
                _isPaused = true;
                UpdateUi(TtsState.Paused);
            }
        }
        catch (Exception ex)
        {
            ShowError("Duraklatma/devam işleminde hata:\n" + ex.Message);
        }
    }

    private void btnStop_Click(object? sender, EventArgs e) => StopSpeaking();

    private void btnClear_Click(object? sender, EventArgs e)
    {
        StopSpeaking();
        rtbText.Clear();
        UpdateUi(TtsState.Ready);
        rtbText.Focus();
    }

    private void trkRate_ValueChanged(object? sender, EventArgs e)
    {
        lblRateValue.Text = trkRate.Value.ToString("+0;-0;0");
    }

    /// <summary>Okumayı durdurur. Duraklatılmış sentezleyici önce devam ettirilmelidir.</summary>
    private void StopSpeaking()
    {
        if (_synth is null) return;
        try
        {
            if (_isPaused)
            {
                _synth.Resume();
                _isPaused = false;
            }
            if (_synth.State != SynthesizerState.Ready)
            {
                _synth.SpeakAsyncCancelAll();
                UpdateUi(TtsState.Stopped);
            }
        }
        catch (Exception ex)
        {
            ShowError("Okuma durdurulurken hata:\n" + ex.Message);
        }
    }

    private void Synth_SpeakProgress(object? sender, SpeakProgressEventArgs e)
    {
        RunOnUi(() =>
        {
            // O an okunan kelimeyi vurgula
            if (e.CharacterPosition + e.CharacterCount > rtbText.TextLength) return;
            ClearHighlight();
            rtbText.Select(e.CharacterPosition, e.CharacterCount);
            rtbText.SelectionBackColor = Color.Gold;
            rtbText.ScrollToCaret();
        });
    }

    private void Synth_SpeakCompleted(object? sender, SpeakCompletedEventArgs e)
    {
        RunOnUi(() =>
        {
            ClearHighlight();
            _isPaused = false;
            UpdateUi(e.Cancelled ? TtsState.Stopped : TtsState.Ready);
        });
    }

    private void ClearHighlight()
    {
        int caret = rtbText.SelectionStart;
        rtbText.SelectAll();
        rtbText.SelectionBackColor = rtbText.BackColor;
        rtbText.Select(Math.Min(caret, rtbText.TextLength), 0);
    }

    private void UpdateUi(TtsState state)
    {
        if (_synth is null && !DesignMode) state = TtsState.Unavailable;

        bool speaking = state is TtsState.Speaking or TtsState.Paused;
        btnSpeak.Enabled = state != TtsState.Unavailable && !speaking;
        btnPause.Enabled = speaking;
        btnPause.Text = state == TtsState.Paused ? "▶ Devam Et" : "⏸ Duraklat";
        btnStop.Enabled = speaking;
        cmbVoice.Enabled = trkRate.Enabled = !speaking && state != TtsState.Unavailable;
        rtbText.ReadOnly = speaking;

        (string text, Color color) = state switch
        {
            TtsState.Speaking => ("Okunuyor...", Color.LightGreen),
            TtsState.Paused => ("Duraklatıldı", Color.Khaki),
            TtsState.Stopped => ("Durduruldu", Color.LightSalmon),
            TtsState.Unavailable => ("Kullanılamıyor", Color.LightGray),
            _ => ("Hazır", SystemColors.Control)
        };
        lblState.Text = "Durum: " + text;
        lblState.BackColor = color;
        StatusChanged?.Invoke(text, color);
    }

    private void RunOnUi(Action action)
    {
        if (IsDisposed) return;
        if (InvokeRequired) BeginInvoke(action);
        else action();
    }

    private static void ShowError(string message) =>
        MessageBox.Show(message, "Text-to-Speech Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);

    private void DisposeSynthesizer()
    {
        if (_synth is null) return;
        _synth.SpeakProgress -= Synth_SpeakProgress;
        _synth.SpeakCompleted -= Synth_SpeakCompleted;
        try { if (_isPaused) _synth.Resume(); _synth.SpeakAsyncCancelAll(); } catch { /* kapanışta yok sayılır */ }
        _synth.Dispose();
        _synth = null;
    }
}
