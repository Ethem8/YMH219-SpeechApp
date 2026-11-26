using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SpeechApp.Speech;

namespace SpeechApp
{
    public partial class MainForm : Form
    {
        private TextToSpeechService _tts;
        private readonly SpeechToTextService _stt = new SpeechToTextService();

        public MainForm()
        {
            InitializeComponent();
            rtbTtsText.Text = "Merhaba! Bu metin YMH219 Speech uygulaması ile sesli olarak okunuyor. " +
                              "Okutmayı duraklatabilir, devam ettirebilir veya durdurabilirsiniz.";
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            InitTextToSpeech();
            InitSpeechToText();
            UpdateUi();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _stt.Dispose();
            if (_tts != null) _tts.Dispose();
        }

        // =====================================================================
        // Metinden sese
        // =====================================================================

        private void InitTextToSpeech()
        {
            try
            {
                _tts = new TextToSpeechService();
            }
            catch (Exception ex)
            {
                // Ses aygıtı yoksa uygulama yine açılır, sadece bu bölüm devre dışı kalır.
                _tts = null;
                ShowError("Metinden sese altyapısı başlatılamadı:\n" + ex.Message);
                return;
            }

            _tts.StateChanged += (s, e) => RunOnUi(OnTtsStateChanged);
            _tts.WordSpoken += (s, e) => RunOnUi(() => HighlightWord(e.Position, e.Length));

            var voices = _tts.GetVoiceNames();
            cmbVoice.Items.AddRange(voices.Cast<object>().ToArray());
            if (voices.Count == 0)
            {
                lblInfo.Text = "Kurulu ses bulunamadı.";
                return;
            }

            // Türkçe ses varsa onu, yoksa sistemin varsayılan sesini seç.
            string turkish = voices.FirstOrDefault(v => v.IndexOf("Turkish", StringComparison.OrdinalIgnoreCase) >= 0
                                                      || v.IndexOf("Tolga", StringComparison.OrdinalIgnoreCase) >= 0);
            cmbVoice.SelectedItem = turkish ?? (voices.Contains(_tts.CurrentVoiceName) ? _tts.CurrentVoiceName : voices[0]);
        }

        private void btnSpeak_Click(object sender, EventArgs e)
        {
            if (_tts == null) return;

            if (_tts.State == TtsState.Paused)
            {
                _tts.Resume();
                return;
            }

            try
            {
                ClearHighlight();
                _tts.Speak(rtbTtsText.Text);
            }
            catch (SpeechAppException ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            if (_tts == null) return;
            if (_tts.State == TtsState.Speaking)
            {
                _tts.Pause();
            }
            else if (_tts.State == TtsState.Paused)
            {
                _tts.Resume();
            }
        }

        private void btnStopSpeak_Click(object sender, EventArgs e)
        {
            if (_tts != null) _tts.Stop();
        }

        private void btnClearTts_Click(object sender, EventArgs e)
        {
            if (_tts != null) _tts.Stop();
            rtbTtsText.Clear();
            rtbTtsText.Focus();
        }

        private void btnSaveTts_Click(object sender, EventArgs e)
        {
            SaveText(rtbTtsText.Text, "metin");
        }

        private void cmbVoice_SelectedIndexChanged(object sender, EventArgs e)
        {
            string voice = cmbVoice.SelectedItem as string;
            if (_tts == null || voice == null) return;
            try
            {
                _tts.SelectVoice(voice);
                lblInfo.Text = "Seçili ses: " + voice;
            }
            catch (SpeechAppException ex)
            {
                ShowError(ex.Message);
            }
        }

        private void trkRate_Scroll(object sender, EventArgs e)
        {
            lblRate.Text = "Hız: " + trkRate.Value;
            if (_tts != null) _tts.Rate = trkRate.Value;
        }

        private void trkVolume_Scroll(object sender, EventArgs e)
        {
            lblVolume.Text = "Ses düzeyi: " + trkVolume.Value;
            if (_tts != null) _tts.Volume = trkVolume.Value;
        }

        private void OnTtsStateChanged()
        {
            if (_tts.State == TtsState.Idle)
            {
                ClearHighlight();
            }
            UpdateUi();
        }

        /// <summary>O an okunan kelimeyi sarı arka planla vurgular.</summary>
        private void HighlightWord(int position, int length)
        {
            if (position < 0 || position + length > rtbTtsText.TextLength) return;
            ClearHighlight();
            rtbTtsText.Select(position, length);
            rtbTtsText.SelectionBackColor = Color.Gold;
            rtbTtsText.ScrollToCaret();
        }

        private void ClearHighlight()
        {
            int start = rtbTtsText.SelectionStart;
            rtbTtsText.SelectAll();
            rtbTtsText.SelectionBackColor = rtbTtsText.BackColor;
            rtbTtsText.Select(Math.Min(start, rtbTtsText.TextLength), 0);
        }

        // =====================================================================
        // Sesten metne
        // =====================================================================

        /// <summary>Açılır listede dil kodunu ve görünen adını birlikte tutar.</summary>
        private class CultureItem
        {
            public CultureItem(CultureInfo culture)
            {
                Culture = culture;
            }

            public CultureInfo Culture { get; private set; }

            public override string ToString()
            {
                return Culture.Name + " - " + Culture.DisplayName;
            }
        }

        private void InitSpeechToText()
        {
            _stt.Recognized += (s, item) => RunOnUi(() => AppendRecognized(item));
            _stt.Hypothesized += (s, text) => RunOnUi(() => lblHypothesis.Text = "Duyulan: " + text + " ...");
            _stt.AudioLevelChanged += (s, level) => RunOnUi(() => prgLevel.Value = Math.Max(0, Math.Min(100, level)));
            _stt.ListeningChanged += (s, e) => RunOnUi(UpdateUi);

            var cultures = SpeechToTextService.GetInstalledCultures();
            foreach (var culture in cultures)
            {
                cmbRecognizer.Items.Add(new CultureItem(culture));
            }

            if (cmbRecognizer.Items.Count == 0)
            {
                cmbRecognizer.Items.Add("(kurulu tanıyıcı yok)");
                cmbRecognizer.SelectedIndex = 0;
                lblHypothesis.Text = "Bu bilgisayarda konuşma tanıyıcı bulunamadı. Ayarlar > Zaman ve dil > Konuşma bölümünden bir dil ekleyin.";
                return;
            }

            // Mümkünse Türkçe, yoksa İngilizce (ABD), yoksa ilk tanıyıcı.
            int index = cultures.FindIndex(c => c.Name == "tr-TR");
            if (index < 0) index = cultures.FindIndex(c => c.Name == "en-US");
            cmbRecognizer.SelectedIndex = Math.Max(0, index);
        }

        private void btnListen_Click(object sender, EventArgs e)
        {
            var item = cmbRecognizer.SelectedItem as CultureItem;
            try
            {
                // Kendi sesimizi tanımaya çalışmasın diye okutma durdurulur.
                if (_tts != null) _tts.Stop();
                _stt.Start(item != null ? item.Culture : null);
                lblHypothesis.Text = "Duyulan: (konuşmanızı bekliyorum)";
            }
            catch (SpeechAppException ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnStopListen_Click(object sender, EventArgs e)
        {
            _stt.Stop();
            prgLevel.Value = 0;
            lblHypothesis.Text = "Duyulan: -";
        }

        private void btnClearStt_Click(object sender, EventArgs e)
        {
            rtbSttText.Clear();
            lstResults.Items.Clear();
            lblHypothesis.Text = "Duyulan: -";
        }

        private void btnSaveStt_Click(object sender, EventArgs e)
        {
            // Metnin altına zaman damgalı sonuç listesi de eklenir.
            var builder = new StringBuilder();
            builder.AppendLine(rtbSttText.Text.Trim());
            if (lstResults.Items.Count > 0)
            {
                builder.AppendLine();
                builder.AppendLine("--- Tanıma sonuçları ---");
                foreach (var item in lstResults.Items)
                {
                    builder.AppendLine(item.ToString());
                }
            }
            SaveText(builder.ToString(), "konusma");
        }

        private void btnSttToTts_Click(object sender, EventArgs e)
        {
            if (rtbSttText.TextLength == 0)
            {
                ShowError("Önce konuşarak metin oluşturun.");
                return;
            }
            _stt.Stop();
            rtbTtsText.Text = rtbSttText.Text;
            tabControl.SelectedTab = tabTts;
            btnSpeak_Click(sender, e);
        }

        private void AppendRecognized(RecognitionItem item)
        {
            if (rtbSttText.TextLength > 0 && !rtbSttText.Text.EndsWith(" "))
            {
                rtbSttText.AppendText(" ");
            }
            rtbSttText.AppendText(item.Text);
            rtbSttText.ScrollToCaret();

            lstResults.Items.Add(item);
            lstResults.TopIndex = lstResults.Items.Count - 1;
            lblHypothesis.Text = "Duyulan: -";
        }

        // =====================================================================
        // Ortak
        // =====================================================================

        private void UpdateUi()
        {
            bool ttsReady = _tts != null;
            TtsState ttsState = ttsReady ? _tts.State : TtsState.Idle;

            btnSpeak.Enabled = ttsReady && ttsState != TtsState.Speaking;
            btnSpeak.Text = ttsState == TtsState.Paused ? "▶ Devam Et" : "▶ Okut";
            btnPause.Enabled = ttsReady && ttsState != TtsState.Idle;
            btnPause.Text = ttsState == TtsState.Paused ? "▶ Devam Et" : "❚❚ Duraklat";
            btnStopSpeak.Enabled = ttsReady && ttsState != TtsState.Idle;
            rtbTtsText.ReadOnly = ttsState != TtsState.Idle;
            cmbVoice.Enabled = ttsReady && ttsState == TtsState.Idle;

            bool listening = _stt.IsListening;
            bool hasRecognizer = cmbRecognizer.SelectedItem is CultureItem;
            btnListen.Enabled = !listening && hasRecognizer;
            btnStopListen.Enabled = listening;
            cmbRecognizer.Enabled = !listening && hasRecognizer;
            if (!listening) prgLevel.Value = 0;

            // Hangi işlemin aktif olduğu durum çubuğunda açıkça gösterilir.
            if (listening)
            {
                SetActive("Aktif işlem: ● Dinleniyor (Speech-to-Text)", Color.Firebrick);
            }
            else if (ttsState == TtsState.Speaking)
            {
                SetActive("Aktif işlem: ▶ Okunuyor (Text-to-Speech)", Color.SeaGreen);
            }
            else if (ttsState == TtsState.Paused)
            {
                SetActive("Aktif işlem: ❚❚ Okuma duraklatıldı", Color.DarkOrange);
            }
            else
            {
                SetActive("Aktif işlem: yok", Color.DimGray);
            }
        }

        private void SetActive(string text, Color color)
        {
            lblActive.Text = text;
            lblActive.ForeColor = color;
        }

        private void SaveText(string text, string defaultName)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                ShowError("Kaydedilecek metin yok.");
                return;
            }

            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "Metin dosyası (*.txt)|*.txt";
                dialog.FileName = defaultName + "-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".txt";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    File.WriteAllText(dialog.FileName, text, new UTF8Encoding(true));
                    lblInfo.Text = "Kaydedildi: " + dialog.FileName;
                }
                catch (IOException ex)
                {
                    ShowError("Dosya yazılamadı: " + ex.Message);
                }
                catch (UnauthorizedAccessException ex)
                {
                    ShowError("Bu konuma yazma izniniz yok: " + ex.Message);
                }
            }
        }

        private void RunOnUi(Action action)
        {
            if (IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(action); }
                catch (InvalidOperationException) { }
            }
            else
            {
                action();
            }
        }

        private void ShowError(string message)
        {
            MessageBox.Show(this, message, "Speech App", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
