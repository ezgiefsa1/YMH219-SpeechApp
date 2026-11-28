using System.Collections.Generic;
using System.IO;
using System.Text;

namespace YMH219_SpeechApp
{
    /// <summary>
    /// Tanınan metinleri .txt dosyasına kaydeden yardımcı sınıf.
    /// </summary>
    public static class TranscriptFileWriter
    {
        public static void Save(string path, string fullText, IEnumerable<RecognitionEntry> entries)
        {
            using (var writer = new StreamWriter(path, false, Encoding.UTF8))
            {
                writer.WriteLine("=== Tanınan Metin ===");
                writer.WriteLine(fullText);
                writer.WriteLine();
                writer.WriteLine("=== Zaman Damgalı Kayıtlar ===");
                foreach (RecognitionEntry entry in entries)
                    writer.WriteLine(entry.ToString());
            }
        }
    }
}
