using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Speech.Recognition;

namespace SpeechApp.Speech
{
    /// <summary>
    /// SpeechRecognitionEngine ile mikrofondan dikte (serbest konuşma) tanıma servisi.
    /// Olaylar arka plan iş parçacığından gelebilir; arayüz Invoke ile güncellemelidir.
    /// </summary>
    public class SpeechToTextService : IDisposable
    {
        private SpeechRecognitionEngine _engine;

        public bool IsListening { get; private set; }

        public event EventHandler<RecognitionItem> Recognized;

        /// <summary>Kesinleşmemiş ara tahmin (kullanıcı konuşurken).</summary>
        public event EventHandler<string> Hypothesized;

        /// <summary>Mikrofon ses seviyesi (0-100).</summary>
        public event EventHandler<int> AudioLevelChanged;

        public event EventHandler ListeningChanged;

        /// <summary>
        /// Bilgisayarda kurulu konuşma tanıyıcılarının dil kodları (ör. "en-US").
        /// Hiç tanıyıcı yoksa boş liste döner.
        /// </summary>
        public static List<CultureInfo> GetInstalledCultures()
        {
            try
            {
                return SpeechRecognitionEngine.InstalledRecognizers()
                    .Select(r => r.Culture)
                    .ToList();
            }
            catch (Exception)
            {
                // Konuşma altyapısı bu sistemde hiç bulunmayabilir.
                return new List<CultureInfo>();
            }
        }

        public void Start(CultureInfo culture)
        {
            if (IsListening) return;

            if (culture == null)
            {
                throw new SpeechAppException(
                    "Bu bilgisayarda kurulu bir konuşma tanıyıcı bulunamadı.\n" +
                    "Ayarlar > Zaman ve dil > Konuşma bölümünden bir konuşma dili ekleyin.");
            }

            try
            {
                _engine = new SpeechRecognitionEngine(culture);
            }
            catch (ArgumentException ex)
            {
                throw new SpeechAppException("\"" + culture.Name + "\" dili için konuşma tanıyıcı bulunamadı.", ex);
            }

            try
            {
                _engine.LoadGrammar(new DictationGrammar());
                _engine.SetInputToDefaultAudioDevice();
            }
            catch (InvalidOperationException ex)
            {
                DisposeEngine();
                throw new SpeechAppException(
                    "Mikrofona erişilemedi. Mikrofonun takılı olduğundan ve\n" +
                    "Ayarlar > Gizlilik > Mikrofon izninin açık olduğundan emin olun.", ex);
            }

            _engine.SpeechRecognized += Engine_SpeechRecognized;
            _engine.SpeechHypothesized += Engine_SpeechHypothesized;
            _engine.AudioLevelUpdated += Engine_AudioLevelUpdated;

            _engine.RecognizeAsync(RecognizeMode.Multiple);
            SetListening(true);
        }

        public void Stop()
        {
            if (!IsListening) return;
            try
            {
                _engine.RecognizeAsyncCancel();
            }
            catch (InvalidOperationException)
            {
            }
            DisposeEngine();
            SetListening(false);
        }

        private void Engine_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            if (e.Result == null || string.IsNullOrWhiteSpace(e.Result.Text)) return;
            var handler = Recognized;
            if (handler != null) handler(this, new RecognitionItem(DateTime.Now, e.Result.Text, e.Result.Confidence));
        }

        private void Engine_SpeechHypothesized(object sender, SpeechHypothesizedEventArgs e)
        {
            var handler = Hypothesized;
            if (handler != null && e.Result != null) handler(this, e.Result.Text);
        }

        private void Engine_AudioLevelUpdated(object sender, AudioLevelUpdatedEventArgs e)
        {
            var handler = AudioLevelChanged;
            if (handler != null) handler(this, e.AudioLevel);
        }

        private void SetListening(bool value)
        {
            IsListening = value;
            var handler = ListeningChanged;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        private void DisposeEngine()
        {
            if (_engine == null) return;
            _engine.SpeechRecognized -= Engine_SpeechRecognized;
            _engine.SpeechHypothesized -= Engine_SpeechHypothesized;
            _engine.AudioLevelUpdated -= Engine_AudioLevelUpdated;
            _engine.Dispose();
            _engine = null;
        }

        public void Dispose()
        {
            Stop();
            DisposeEngine();
        }
    }
}
