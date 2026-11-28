using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Speech.Recognition;
using System.Windows.Forms;

namespace YMH219_SpeechApp
{
    public partial class Form1 : Form
    {
        private TextToSpeechService _tts;
        private readonly SpeechToTextService _stt = new SpeechToTextService();
        private List<RecognizerInfo> _recognizers = new List<RecognizerInfo>();
        private readonly List<RecognitionEntry> _entries = new List<RecognitionEntry>();

        public Form1()
        {
            InitializeComponent();

            // Buton ve form olaylarını metotlara bağla
            btnSpeak.Click += btnSpeak_Click;
            btnPause.Click += btnPause_Click;
            btnStop.Click += btnStop_Click;
            btnTtsClear.Click += btnTtsClear_Click;
            trkRate.ValueChanged += trkRate_ValueChanged;
            cmbVoice.SelectedIndexChanged += cmbVoice_SelectedIndexChanged;

            btnListenStart.Click += btnListenStart_Click;
            btnListenStop.Click += btnListenStop_Click;
            btnSttClear.Click += btnSttClear_Click;
            btnSave.Click += btnSave_Click;

            _stt.TextRecognized += Stt_TextRecognized;
            _stt.AudioLevelChanged += Stt_AudioLevelChanged;

            this.Load += Form1_Load;
            this.FormClosing += Form1_FormClosing;
        }

        // ================= Açılış ve kapanış =================

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadVoices();
            LoadRecognizers();
            UpdateUi();
        }

        private void LoadVoices()
        {
            try
            {
                _tts = new TextToSpeechService();
                _tts.StateChanged += Tts_StateChanged;

                foreach (string name in _tts.GetVoiceNames())
                    cmbVoice.Items.Add(name);

                // Türkçe ses varsa onu seç, yoksa ilk sesi seç
                string turkish = _tts.FindTurkishVoice();
                if (turkish != null)
                    cmbVoice.SelectedItem = turkish;
                else if (cmbVoice.Items.Count > 0)
                    cmbVoice.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                _tts = null;
                MessageBox.Show("Seslendirme servisi başlatılamadı:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRecognizers()
        {
            _recognizers = SpeechToTextService.GetRecognizers();
            foreach (RecognizerInfo r in _recognizers)
                cmbRecognizer.Items.Add(r.Culture.Name + " - " + r.Description);

            if (_recognizers.Count == 0)
            {
                cmbRecognizer.Items.Add("(Kurulu tanıyıcı yok)");
                cmbRecognizer.SelectedIndex = 0;
                return;
            }

            // Türkçe tanıyıcı varsa onu seç, yoksa ilkini seç
            int index = _recognizers.FindIndex(r => r.Culture.TwoLetterISOLanguageName == "tr");
            cmbRecognizer.SelectedIndex = index >= 0 ? index : 0;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            _stt.Dispose();
            _tts?.Dispose();
        }

        // ================= Text-to-Speech =================

        private void btnSpeak_Click(object sender, EventArgs e)
        {
            if (_tts == null)
            {
                MessageBox.Show("Seslendirme servisi kullanılamıyor.", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTtsInput.Text))
            {
                MessageBox.Show("Lütfen okunacak bir metin yazın.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _tts.Rate = trkRate.Value;
                _tts.Speak(txtTtsInput.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Metin okunamadı:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            UpdateUi();
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            if (_tts == null) return;

            // Aynı buton hem Duraklat hem Devam Et görevi görür
            if (_tts.IsPaused)
                _tts.Resume();
            else
                _tts.Pause();
            UpdateUi();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            _tts?.Stop();
            UpdateUi();
        }

        private void btnTtsClear_Click(object sender, EventArgs e)
        {
            _tts?.Stop();
            txtTtsInput.Clear();
            UpdateUi();
        }

        private void trkRate_ValueChanged(object sender, EventArgs e)
        {
            lblRateValue.Text = trkRate.Value.ToString();
            if (_tts != null)
                _tts.Rate = trkRate.Value;
        }

        private void cmbVoice_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_tts == null || cmbVoice.SelectedItem == null) return;
            try
            {
                _tts.SelectVoice(cmbVoice.SelectedItem.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ses seçilemedi:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Tts_StateChanged(object sender, EventArgs e)
        {
            RunOnUi(UpdateUi);
        }

        // ================= Speech-to-Text =================

        private void btnListenStart_Click(object sender, EventArgs e)
        {
            RecognizerInfo selected = null;
            if (_recognizers.Count > 0 && cmbRecognizer.SelectedIndex >= 0)
                selected = _recognizers[cmbRecognizer.SelectedIndex];

            try
            {
                _stt.Start(selected);
            }
            catch (Exception ex)
            {
                // Mikrofon yoksa veya tanıyıcı kurulu değilse anlaşılır mesaj göster
                MessageBox.Show(ex.Message, "Konuşma Tanıma Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            UpdateUi();
        }

        private void btnListenStop_Click(object sender, EventArgs e)
        {
            _stt.Stop();
            prgMicLevel.Value = 0;
            UpdateUi();
        }

        private void btnSttClear_Click(object sender, EventArgs e)
        {
            txtSttOutput.Clear();
            lstHistory.Items.Clear();
            _entries.Clear();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtSttOutput.TextLength == 0 && _entries.Count == 0)
            {
                MessageBox.Show("Kaydedilecek metin yok.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "Metin dosyası (*.txt)|*.txt";
                dialog.FileName = "konusma_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";
                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    TranscriptFileWriter.Save(dialog.FileName, txtSttOutput.Text, _entries);
                    MessageBox.Show("Dosya kaydedildi:\n" + dialog.FileName, "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    MessageBox.Show("Dosya kaydedilemedi:\n" + ex.Message, "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Stt_TextRecognized(object sender, RecognitionEntry entry)
        {
            // Bu olay arka plan iş parçacığından gelir, arayüzü UI iş parçacığında güncelle
            RunOnUi(() =>
            {
                _entries.Add(entry);
                lstHistory.Items.Add(entry);
                lstHistory.TopIndex = lstHistory.Items.Count - 1;
                txtSttOutput.AppendText(entry.Text + " ");
            });
        }

        private void Stt_AudioLevelChanged(object sender, int level)
        {
            RunOnUi(() =>
            {
                if (_stt.IsListening)
                    prgMicLevel.Value = Math.Max(0, Math.Min(100, level));
            });
        }

        // ================= Arayüz yardımcıları =================

        /// <summary>Hangi işlemin aktif olduğunu üstteki etikette ve butonlarda gösterir.</summary>
        private void UpdateUi()
        {
            bool speaking = _tts != null && _tts.IsSpeaking;
            bool paused = _tts != null && _tts.IsPaused;
            bool listening = _stt.IsListening;

            if (listening && (speaking || paused))
            {
                lblActive.Text = "● Dinleniyor  +  ▶ Okunuyor";
                lblActive.BackColor = Color.Gold;
            }
            else if (listening)
            {
                lblActive.Text = "● Dinleniyor (Speech-to-Text aktif) - konuşabilirsiniz";
                lblActive.BackColor = Color.LightCoral;
            }
            else if (paused)
            {
                lblActive.Text = "❚❚ Okuma duraklatıldı";
                lblActive.BackColor = Color.Orange;
            }
            else if (speaking)
            {
                lblActive.Text = "▶ Okunuyor (Text-to-Speech aktif)";
                lblActive.BackColor = Color.LightGreen;
            }
            else
            {
                lblActive.Text = "Hazır";
                lblActive.BackColor = Color.Gainsboro;
            }

            btnSpeak.Enabled = _tts != null;
            btnPause.Enabled = speaking || paused;
            btnPause.Text = paused ? "Devam Et" : "Duraklat";
            btnStop.Enabled = speaking || paused;

            btnListenStart.Enabled = !listening;
            btnListenStop.Enabled = listening;
            cmbRecognizer.Enabled = !listening;
        }

        private void RunOnUi(Action action)
        {
            if (IsDisposed || Disposing) return;
            if (InvokeRequired)
                BeginInvoke(action);
            else
                action();
        }
    }
}
