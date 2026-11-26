using System;
using System.Collections.Generic;
using System.Linq;
using System.Speech.Synthesis;

namespace SpeechApp.Speech
{
    /// <summary>
    /// SpeechSynthesizer sınıfını saran metinden sese servisi.
    /// Okutma, duraklatma, devam ettirme, durdurma, ses ve hız ayarı sağlar.
    /// </summary>
    public class TextToSpeechService : IDisposable
    {
        private readonly SpeechSynthesizer _synth;
        private TtsState _state = TtsState.Idle;

        // Durdurulan eski okutmanın geç gelen olayları yeni okutmayı etkilemesin diye
        // o anki okutma (Prompt) saklanır.
        private Prompt _currentPrompt;

        public TextToSpeechService()
        {
            _synth = new SpeechSynthesizer();
            _synth.SetOutputToDefaultAudioDevice();
            _synth.SpeakProgress += Synth_SpeakProgress;
            _synth.SpeakCompleted += Synth_SpeakCompleted;
        }

        public TtsState State
        {
            get { return _state; }
        }

        /// <summary>Okunan kelimenin metindeki konumu (vurgulamak için).</summary>
        public event EventHandler<WordProgressEventArgs> WordSpoken;

        public event EventHandler StateChanged;

        /// <summary>Bilgisayarda kurulu ve etkin ses adları.</summary>
        public List<string> GetVoiceNames()
        {
            return _synth.GetInstalledVoices()
                .Where(v => v.Enabled)
                .Select(v => v.VoiceInfo.Name)
                .ToList();
        }

        public string CurrentVoiceName
        {
            get { return _synth.Voice != null ? _synth.Voice.Name : string.Empty; }
        }

        public void SelectVoice(string name)
        {
            try
            {
                _synth.SelectVoice(name);
            }
            catch (ArgumentException ex)
            {
                throw new SpeechAppException("Ses seçilemedi: " + name, ex);
            }
        }

        /// <summary>Konuşma hızı: -10 (yavaş) ile 10 (hızlı) arası.</summary>
        public int Rate
        {
            get { return _synth.Rate; }
            set { _synth.Rate = Math.Max(-10, Math.Min(10, value)); }
        }

        /// <summary>Ses yüksekliği: 0-100.</summary>
        public int Volume
        {
            get { return _synth.Volume; }
            set { _synth.Volume = Math.Max(0, Math.Min(100, value)); }
        }

        public void Speak(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                throw new SpeechAppException("Okunacak metin boş.");
            }

            Stop();
            try
            {
                _currentPrompt = _synth.SpeakAsync(text);
            }
            catch (InvalidOperationException ex)
            {
                throw new SpeechAppException("Ses çıkışı başlatılamadı. Hoparlör/ses aygıtını kontrol edin.", ex);
            }
            SetState(TtsState.Speaking);
        }

        public void Pause()
        {
            if (_state != TtsState.Speaking) return;
            _synth.Pause();
            SetState(TtsState.Paused);
        }

        public void Resume()
        {
            if (_state != TtsState.Paused) return;
            _synth.Resume();
            SetState(TtsState.Speaking);
        }

        public void Stop()
        {
            if (_state == TtsState.Idle) return;

            // Duraklatılmış sentezleyici iptal edilmeden önce devam ettirilmelidir,
            // aksi halde sonraki okutmalar duraklatılmış kalır.
            if (_state == TtsState.Paused)
            {
                _synth.Resume();
            }
            _currentPrompt = null;
            _synth.SpeakAsyncCancelAll();
            SetState(TtsState.Idle);
        }

        private void Synth_SpeakProgress(object sender, SpeakProgressEventArgs e)
        {
            if (e.Prompt != _currentPrompt) return;
            var handler = WordSpoken;
            if (handler != null) handler(this, new WordProgressEventArgs(e.CharacterPosition, e.CharacterCount));
        }

        private void Synth_SpeakCompleted(object sender, SpeakCompletedEventArgs e)
        {
            if (e.Prompt != _currentPrompt) return;
            _currentPrompt = null;
            SetState(TtsState.Idle);
        }

        private void SetState(TtsState state)
        {
            if (_state == state) return;
            _state = state;
            var handler = StateChanged;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        public void Dispose()
        {
            _synth.SpeakProgress -= Synth_SpeakProgress;
            _synth.SpeakCompleted -= Synth_SpeakCompleted;
            try { Stop(); } catch (InvalidOperationException) { }
            _synth.Dispose();
        }
    }

    public class WordProgressEventArgs : EventArgs
    {
        public WordProgressEventArgs(int position, int length)
        {
            Position = position;
            Length = length;
        }

        public int Position { get; private set; }
        public int Length { get; private set; }
    }
}
