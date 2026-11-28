using System;
using System.Collections.Generic;
using System.Speech.Recognition;

namespace YMH219_SpeechApp
{
    /// <summary>
    /// Mikrofondan gelen konuşmayı metne çeviren (Speech-to-Text) sınıf.
    /// System.Speech kütüphanesindeki SpeechRecognitionEngine nesnesini sarmalar.
    /// </summary>
    public class SpeechToTextService : IDisposable
    {
        private SpeechRecognitionEngine _engine;

        /// <summary>Bir cümle tanındığında tetiklenir.</summary>
        public event EventHandler<RecognitionEntry> TextRecognized;

        /// <summary>Mikrofon ses seviyesi değiştiğinde tetiklenir (0-100).</summary>
        public event EventHandler<int> AudioLevelChanged;

        public bool IsListening { get; private set; }

        /// <summary>Bilgisayarda kurulu konuşma tanıyıcılarını döndürür.</summary>
        public static List<RecognizerInfo> GetRecognizers()
        {
            try
            {
                return new List<RecognizerInfo>(SpeechRecognitionEngine.InstalledRecognizers());
            }
            catch (Exception)
            {
                // Bazı Windows kurulumlarında (ör. konuşma dili paketi yoksa)
                // tanıyıcı listesi okunamaz ve hata fırlatır. Boş liste döndürürüz,
                // kullanıcı Dinlemeyi Başlat'a basınca anlaşılır mesaj görür.
                return new List<RecognizerInfo>();
            }
        }

        /// <summary>Seçilen tanıyıcı ile mikrofonu dinlemeye başlar.</summary>
        public void Start(RecognizerInfo recognizer)
        {
            if (IsListening)
                return;
            if (recognizer == null)
                throw new InvalidOperationException(
                    "Bilgisayarda kurulu bir konuşma tanıyıcı bulunamadı.\n" +
                    "Ayarlar > Saat ve dil > Dil bölümünden 'English (United States)' dilini " +
                    "konuşma tanıma özelliğiyle ekleyin.");

            _engine = new SpeechRecognitionEngine(recognizer);
            try
            {
                // Mikrofon yoksa bu satır InvalidOperationException fırlatır
                _engine.SetInputToDefaultAudioDevice();
            }
            catch (InvalidOperationException)
            {
                _engine.Dispose();
                _engine = null;
                throw new InvalidOperationException(
                    "Mikrofona erişilemedi.\nMikrofonun takılı olduğundan ve " +
                    "Windows Ayarlar > Gizlilik > Mikrofon izninin açık olduğundan emin olun.");
            }

            // Serbest konuşma (dikte) dil bilgisi: her türlü cümleyi tanımaya çalışır
            _engine.LoadGrammar(new DictationGrammar());
            _engine.SpeechRecognized += Engine_SpeechRecognized;
            _engine.AudioLevelUpdated += Engine_AudioLevelUpdated;

            // Multiple: tek cümleden sonra durmaz, Durdur'a basılana kadar dinler
            _engine.RecognizeAsync(RecognizeMode.Multiple);
            IsListening = true;
        }

        /// <summary>Dinlemeyi durdurur ve motoru serbest bırakır.</summary>
        public void Stop()
        {
            if (_engine == null)
                return;

            _engine.SpeechRecognized -= Engine_SpeechRecognized;
            _engine.AudioLevelUpdated -= Engine_AudioLevelUpdated;
            _engine.RecognizeAsyncCancel();
            _engine.Dispose();
            _engine = null;
            IsListening = false;
        }

        private void Engine_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            var entry = new RecognitionEntry(e.Result.Text, e.Result.Confidence);
            TextRecognized?.Invoke(this, entry);
        }

        private void Engine_AudioLevelUpdated(object sender, AudioLevelUpdatedEventArgs e)
        {
            AudioLevelChanged?.Invoke(this, e.AudioLevel);
        }

        public void Dispose()
        {
            Stop();
        }
    }
}
