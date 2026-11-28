using System;

namespace YMH219_SpeechApp
{
    /// <summary>
    /// Tanınan tek bir konuşma sonucunu temsil eder (zaman, metin, güven oranı).
    /// </summary>
    public class RecognitionEntry
    {
        public DateTime Time { get; }
        public string Text { get; }
        public float Confidence { get; }   // 0 ile 1 arası

        public RecognitionEntry(string text, float confidence)
        {
            Time = DateTime.Now;
            Text = text;
            Confidence = confidence;
        }

        /// <summary>ListBox'ta görünen hali: [14:05:12] merhaba dünya (%87)</summary>
        public override string ToString()
        {
            return $"[{Time:HH:mm:ss}] {Text} (%{Confidence * 100:0})";
        }
    }
}
