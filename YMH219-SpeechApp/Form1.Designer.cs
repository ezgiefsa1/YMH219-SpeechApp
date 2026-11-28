namespace YMH219_SpeechApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblActive = new System.Windows.Forms.Label();
            this.grpTts = new System.Windows.Forms.GroupBox();
            this.txtTtsInput = new System.Windows.Forms.RichTextBox();
            this.lblVoice = new System.Windows.Forms.Label();
            this.cmbVoice = new System.Windows.Forms.ComboBox();
            this.lblRate = new System.Windows.Forms.Label();
            this.trkRate = new System.Windows.Forms.TrackBar();
            this.lblRateValue = new System.Windows.Forms.Label();
            this.btnSpeak = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnTtsClear = new System.Windows.Forms.Button();
            this.grpStt = new System.Windows.Forms.GroupBox();
            this.lblRecognizer = new System.Windows.Forms.Label();
            this.cmbRecognizer = new System.Windows.Forms.ComboBox();
            this.btnListenStart = new System.Windows.Forms.Button();
            this.btnListenStop = new System.Windows.Forms.Button();
            this.lblMic = new System.Windows.Forms.Label();
            this.prgMicLevel = new System.Windows.Forms.ProgressBar();
            this.txtSttOutput = new System.Windows.Forms.RichTextBox();
            this.lblHistory = new System.Windows.Forms.Label();
            this.lstHistory = new System.Windows.Forms.ListBox();
            this.btnSttClear = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.grpTts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkRate)).BeginInit();
            this.grpStt.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblActive
            // 
            this.lblActive.BackColor = System.Drawing.Color.Gainsboro;
            this.lblActive.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblActive.Location = new System.Drawing.Point(12, 12);
            this.lblActive.Name = "lblActive";
            this.lblActive.Size = new System.Drawing.Size(860, 36);
            this.lblActive.TabIndex = 0;
            this.lblActive.Text = "Hazır";
            this.lblActive.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpTts
            // 
            this.grpTts.Controls.Add(this.txtTtsInput);
            this.grpTts.Controls.Add(this.lblVoice);
            this.grpTts.Controls.Add(this.cmbVoice);
            this.grpTts.Controls.Add(this.lblRate);
            this.grpTts.Controls.Add(this.trkRate);
            this.grpTts.Controls.Add(this.lblRateValue);
            this.grpTts.Controls.Add(this.btnSpeak);
            this.grpTts.Controls.Add(this.btnPause);
            this.grpTts.Controls.Add(this.btnStop);
            this.grpTts.Controls.Add(this.btnTtsClear);
            this.grpTts.Location = new System.Drawing.Point(12, 60);
            this.grpTts.Name = "grpTts";
            this.grpTts.Size = new System.Drawing.Size(420, 480);
            this.grpTts.TabIndex = 1;
            this.grpTts.TabStop = false;
            this.grpTts.Text = "Metni Sesli Oku (Text-to-Speech)";
            // 
            // txtTtsInput
            // 
            this.txtTtsInput.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTtsInput.Location = new System.Drawing.Point(12, 25);
            this.txtTtsInput.Name = "txtTtsInput";
            this.txtTtsInput.Size = new System.Drawing.Size(396, 250);
            this.txtTtsInput.TabIndex = 0;
            this.txtTtsInput.Text = "Merhaba, bu metin sesli olarak okunacak.";
            // 
            // lblVoice
            // 
            this.lblVoice.AutoSize = true;
            this.lblVoice.Location = new System.Drawing.Point(12, 291);
            this.lblVoice.Name = "lblVoice";
            this.lblVoice.Size = new System.Drawing.Size(30, 16);
            this.lblVoice.TabIndex = 1;
            this.lblVoice.Text = "Ses:";
            // 
            // cmbVoice
            // 
            this.cmbVoice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVoice.Location = new System.Drawing.Point(60, 288);
            this.cmbVoice.Name = "cmbVoice";
            this.cmbVoice.Size = new System.Drawing.Size(348, 24);
            this.cmbVoice.TabIndex = 2;
            // 
            // lblRate
            // 
            this.lblRate.AutoSize = true;
            this.lblRate.Location = new System.Drawing.Point(12, 333);
            this.lblRate.Name = "lblRate";
            this.lblRate.Size = new System.Drawing.Size(29, 16);
            this.lblRate.TabIndex = 3;
            this.lblRate.Text = "Hız:";
            // 
            // trkRate
            // 
            this.trkRate.Location = new System.Drawing.Point(60, 325);
            this.trkRate.Maximum = 10;
            this.trkRate.Minimum = -10;
            this.trkRate.Name = "trkRate";
            this.trkRate.Size = new System.Drawing.Size(290, 45);
            this.trkRate.TabIndex = 4;
            this.trkRate.TickFrequency = 2;
            // 
            // lblRateValue
            // 
            this.lblRateValue.AutoSize = true;
            this.lblRateValue.Location = new System.Drawing.Point(360, 333);
            this.lblRateValue.Name = "lblRateValue";
            this.lblRateValue.Size = new System.Drawing.Size(14, 16);
            this.lblRateValue.TabIndex = 5;
            this.lblRateValue.Text = "0";
            // 
            // btnSpeak
            // 
            this.btnSpeak.Location = new System.Drawing.Point(12, 385);
            this.btnSpeak.Name = "btnSpeak";
            this.btnSpeak.Size = new System.Drawing.Size(90, 35);
            this.btnSpeak.TabIndex = 6;
            this.btnSpeak.Text = "Oku";
            this.btnSpeak.UseVisualStyleBackColor = true;
            // 
            // btnPause
            // 
            this.btnPause.Location = new System.Drawing.Point(108, 385);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(90, 35);
            this.btnPause.TabIndex = 7;
            this.btnPause.Text = "Duraklat";
            this.btnPause.UseVisualStyleBackColor = true;
            // 
            // btnStop
            // 
            this.btnStop.Location = new System.Drawing.Point(204, 385);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(90, 35);
            this.btnStop.TabIndex = 8;
            this.btnStop.Text = "Durdur";
            this.btnStop.UseVisualStyleBackColor = true;
            // 
            // btnTtsClear
            // 
            this.btnTtsClear.Location = new System.Drawing.Point(300, 385);
            this.btnTtsClear.Name = "btnTtsClear";
            this.btnTtsClear.Size = new System.Drawing.Size(108, 35);
            this.btnTtsClear.TabIndex = 9;
            this.btnTtsClear.Text = "Temizle";
            this.btnTtsClear.UseVisualStyleBackColor = true;
            // 
            // grpStt
            // 
            this.grpStt.Controls.Add(this.lblRecognizer);
            this.grpStt.Controls.Add(this.cmbRecognizer);
            this.grpStt.Controls.Add(this.btnListenStart);
            this.grpStt.Controls.Add(this.btnListenStop);
            this.grpStt.Controls.Add(this.lblMic);
            this.grpStt.Controls.Add(this.prgMicLevel);
            this.grpStt.Controls.Add(this.txtSttOutput);
            this.grpStt.Controls.Add(this.lblHistory);
            this.grpStt.Controls.Add(this.lstHistory);
            this.grpStt.Controls.Add(this.btnSttClear);
            this.grpStt.Controls.Add(this.btnSave);
            this.grpStt.Location = new System.Drawing.Point(452, 60);
            this.grpStt.Name = "grpStt";
            this.grpStt.Size = new System.Drawing.Size(420, 480);
            this.grpStt.TabIndex = 2;
            this.grpStt.TabStop = false;
            this.grpStt.Text = "Konuşmayı Yazıya Çevir (Speech-to-Text)";
            // 
            // lblRecognizer
            // 
            this.lblRecognizer.AutoSize = true;
            this.lblRecognizer.Location = new System.Drawing.Point(12, 28);
            this.lblRecognizer.Name = "lblRecognizer";
            this.lblRecognizer.Size = new System.Drawing.Size(62, 16);
            this.lblRecognizer.TabIndex = 0;
            this.lblRecognizer.Text = "Tanıyıcı:";
            // 
            // cmbRecognizer
            // 
            this.cmbRecognizer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRecognizer.Location = new System.Drawing.Point(80, 25);
            this.cmbRecognizer.Name = "cmbRecognizer";
            this.cmbRecognizer.Size = new System.Drawing.Size(328, 24);
            this.cmbRecognizer.TabIndex = 1;
            // 
            // btnListenStart
            // 
            this.btnListenStart.Location = new System.Drawing.Point(12, 60);
            this.btnListenStart.Name = "btnListenStart";
            this.btnListenStart.Size = new System.Drawing.Size(130, 35);
            this.btnListenStart.TabIndex = 2;
            this.btnListenStart.Text = "Dinlemeyi Başlat";
            this.btnListenStart.UseVisualStyleBackColor = true;
            // 
            // btnListenStop
            // 
            this.btnListenStop.Location = new System.Drawing.Point(148, 60);
            this.btnListenStop.Name = "btnListenStop";
            this.btnListenStop.Size = new System.Drawing.Size(130, 35);
            this.btnListenStop.TabIndex = 3;
            this.btnListenStop.Text = "Dinlemeyi Durdur";
            this.btnListenStop.UseVisualStyleBackColor = true;
            // 
            // lblMic
            // 
            this.lblMic.AutoSize = true;
            this.lblMic.Location = new System.Drawing.Point(12, 108);
            this.lblMic.Name = "lblMic";
            this.lblMic.Size = new System.Drawing.Size(64, 16);
            this.lblMic.TabIndex = 4;
            this.lblMic.Text = "Mikrofon:";
            // 
            // prgMicLevel
            // 
            this.prgMicLevel.Location = new System.Drawing.Point(80, 105);
            this.prgMicLevel.Name = "prgMicLevel";
            this.prgMicLevel.Size = new System.Drawing.Size(328, 20);
            this.prgMicLevel.TabIndex = 5;
            // 
            // txtSttOutput
            // 
            this.txtSttOutput.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSttOutput.Location = new System.Drawing.Point(12, 135);
            this.txtSttOutput.Name = "txtSttOutput";
            this.txtSttOutput.Size = new System.Drawing.Size(396, 150);
            this.txtSttOutput.TabIndex = 6;
            this.txtSttOutput.Text = "";
            // 
            // lblHistory
            // 
            this.lblHistory.AutoSize = true;
            this.lblHistory.Location = new System.Drawing.Point(12, 292);
            this.lblHistory.Name = "lblHistory";
            this.lblHistory.Size = new System.Drawing.Size(160, 16);
            this.lblHistory.TabIndex = 7;
            this.lblHistory.Text = "Zaman damgalı sonuçlar:";
            // 
            // lstHistory
            // 
            this.lstHistory.FormattingEnabled = true;
            this.lstHistory.ItemHeight = 16;
            this.lstHistory.Location = new System.Drawing.Point(12, 312);
            this.lstHistory.Name = "lstHistory";
            this.lstHistory.Size = new System.Drawing.Size(396, 116);
            this.lstHistory.TabIndex = 8;
            // 
            // btnSttClear
            // 
            this.btnSttClear.Location = new System.Drawing.Point(12, 438);
            this.btnSttClear.Name = "btnSttClear";
            this.btnSttClear.Size = new System.Drawing.Size(130, 32);
            this.btnSttClear.TabIndex = 9;
            this.btnSttClear.Text = "Temizle";
            this.btnSttClear.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(148, 438);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(130, 32);
            this.btnSave.TabIndex = 10;
            this.btnSave.Text = "TXT Kaydet";
            this.btnSave.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 552);
            this.Controls.Add(this.lblActive);
            this.Controls.Add(this.grpTts);
            this.Controls.Add(this.grpStt);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "YMH219 - Speech App (Konuşma Tanıma ve Seslendirme)";
            this.grpTts.ResumeLayout(false);
            this.grpTts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkRate)).EndInit();
            this.grpStt.ResumeLayout(false);
            this.grpStt.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblActive;
        private System.Windows.Forms.GroupBox grpTts;
        private System.Windows.Forms.RichTextBox txtTtsInput;
        private System.Windows.Forms.Label lblVoice;
        private System.Windows.Forms.ComboBox cmbVoice;
        private System.Windows.Forms.Label lblRate;
        private System.Windows.Forms.TrackBar trkRate;
        private System.Windows.Forms.Label lblRateValue;
        private System.Windows.Forms.Button btnSpeak;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnTtsClear;
        private System.Windows.Forms.GroupBox grpStt;
        private System.Windows.Forms.Label lblRecognizer;
        private System.Windows.Forms.ComboBox cmbRecognizer;
        private System.Windows.Forms.Button btnListenStart;
        private System.Windows.Forms.Button btnListenStop;
        private System.Windows.Forms.Label lblMic;
        private System.Windows.Forms.ProgressBar prgMicLevel;
        private System.Windows.Forms.RichTextBox txtSttOutput;
        private System.Windows.Forms.Label lblHistory;
        private System.Windows.Forms.ListBox lstHistory;
        private System.Windows.Forms.Button btnSttClear;
        private System.Windows.Forms.Button btnSave;
    }
}
