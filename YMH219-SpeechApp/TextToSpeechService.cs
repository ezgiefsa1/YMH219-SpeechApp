using System;
using System.Collections.Generic;
using System.Globalization;
using System.Speech.Synthesis;

namespace YMH219_SpeechApp
{
    /// <summary>
    /// Metni sesli okuma (Text-to-Speech) işlemlerini yöneten sınıf.
    /// System.Speech kütüphanesindeki SpeechSynthesizer nesnesini sarmalar.
    /// </summary>
    public class TextToSpeechService : IDisposable
    {
        private readonly SpeechSynthesizer _synth;

        /// <summary>Okuma başladığında, duraklatıldığında veya bittiğinde tetiklenir.</summary>
        public event EventHandler StateChanged;

        public TextToSpeechService()
        {
            _synth = new SpeechSynthesizer();
            _synth.SetOutputToDefaultAudioDevice();
            _synth.StateChanged += (s, e) => StateChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Şu an okuma yapılıyor mu?</summary>
        public bool IsSpeaking => _synth.State == SynthesizerState.Speaking;

        /// <summary>Okuma duraklatılmış mı?</summary>
        public bool IsPaused => _synth.State == SynthesizerState.Paused;

        /// <summary>Okuma hızı: -10 (yavaş) ile 10 (hızlı) arası.</summary>
        public int Rate
        {
            get => _synth.Rate;
            set => _synth.Rate = Math.Max(-10, Math.Min(10, value));
        }

        /// <summary>Bilgisayarda kurulu seslerin adlarını döndürür.</summary>
        public List<string> GetVoiceNames()
        {
            var names = new List<string>();
            foreach (InstalledVoice voice in _synth.GetInstalledVoices())
            {
                if (voice.Enabled)
                    names.Add(voice.VoiceInfo.Name);
            }
            return names;
        }

        /// <summary>Varsa Türkçe sesin adını, yoksa null döndürür.</summary>
        public string FindTurkishVoice()
        {
            foreach (InstalledVoice voice in _synth.GetInstalledVoices())
            {
                if (voice.Enabled && voice.VoiceInfo.Culture.TwoLetterISOLanguageName == "tr")
                    return voice.VoiceInfo.Name;
            }
            return null;
        }

        /// <summary>Okuma için kullanılacak sesi seçer.</summary>
        public void SelectVoice(string voiceName)
        {
            if (!string.IsNullOrEmpty(voiceName))
                _synth.SelectVoice(voiceName);
        }

        /// <summary>Verilen metni arka planda (arayüzü dondurmadan) okur.</summary>
        public void Speak(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Okunacak metin boş olamaz.");

            // Önceki okuma varsa iptal et, sonra yenisini başlat
            Stop();
            _synth.SpeakAsync(text);
        }

        public void Pause()
        {
            if (IsSpeaking)
                _synth.Pause();
        }

        public void Resume()
        {
            if (IsPaused)
                _synth.Resume();
        }

        public void Stop()
        {
            // Duraklatılmış okuma iptal edilmeden önce devam ettirilmelidir
            if (IsPaused)
                _synth.Resume();
            _synth.SpeakAsyncCancelAll();
        }

        public void Dispose()
        {
            Stop();
            _synth.Dispose();
        }
    }
}
