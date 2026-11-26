namespace SpeechApp
{
    partial class MainForm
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

        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabTts = new System.Windows.Forms.TabPage();
            this.rtbTtsText = new System.Windows.Forms.RichTextBox();
            this.grpTtsSettings = new System.Windows.Forms.GroupBox();
            this.lblVoice = new System.Windows.Forms.Label();
            this.cmbVoice = new System.Windows.Forms.ComboBox();
            this.lblRate = new System.Windows.Forms.Label();
            this.trkRate = new System.Windows.Forms.TrackBar();
            this.lblVolume = new System.Windows.Forms.Label();
            this.trkVolume = new System.Windows.Forms.TrackBar();
            this.btnSpeak = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.btnStopSpeak = new System.Windows.Forms.Button();
            this.btnClearTts = new System.Windows.Forms.Button();
            this.btnSaveTts = new System.Windows.Forms.Button();
            this.tabStt = new System.Windows.Forms.TabPage();
            this.lblRecognizer = new System.Windows.Forms.Label();
            this.cmbRecognizer = new System.Windows.Forms.ComboBox();
            this.btnListen = new System.Windows.Forms.Button();
            this.btnStopListen = new System.Windows.Forms.Button();
            this.lblLevel = new System.Windows.Forms.Label();
            this.prgLevel = new System.Windows.Forms.ProgressBar();
            this.rtbSttText = new System.Windows.Forms.RichTextBox();
            this.lblResults = new System.Windows.Forms.Label();
            this.lstResults = new System.Windows.Forms.ListBox();
            this.lblHypothesis = new System.Windows.Forms.Label();
            this.btnClearStt = new System.Windows.Forms.Button();
            this.btnSaveStt = new System.Windows.Forms.Button();
            this.btnSttToTts = new System.Windows.Forms.Button();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblActive = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblInfo = new System.Windows.Forms.ToolStripStatusLabel();
            this.tabControl.SuspendLayout();
            this.tabTts.SuspendLayout();
            this.grpTtsSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkVolume)).BeginInit();
            this.tabStt.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            //
            // tabControl
            //
            this.tabControl.Controls.Add(this.tabTts);
            this.tabControl.Controls.Add(this.tabStt);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Name = "tabControl";
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(820, 518);
            //
            // tabTts
            //
            this.tabTts.Controls.Add(this.rtbTtsText);
            this.tabTts.Controls.Add(this.grpTtsSettings);
            this.tabTts.Controls.Add(this.btnSpeak);
            this.tabTts.Controls.Add(this.btnPause);
            this.tabTts.Controls.Add(this.btnStopSpeak);
            this.tabTts.Controls.Add(this.btnClearTts);
            this.tabTts.Controls.Add(this.btnSaveTts);
            this.tabTts.Name = "tabTts";
            this.tabTts.Location = new System.Drawing.Point(4, 24);
            this.tabTts.Padding = new System.Windows.Forms.Padding(3);
            this.tabTts.Size = new System.Drawing.Size(812, 490);
            this.tabTts.Text = "Metinden Sese (Text-to-Speech)";
            this.tabTts.UseVisualStyleBackColor = true;
            //
            // rtbTtsText
            //
            this.rtbTtsText.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.rtbTtsText.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.rtbTtsText.HideSelection = false;
            this.rtbTtsText.Location = new System.Drawing.Point(12, 12);
            this.rtbTtsText.Name = "rtbTtsText";
            this.rtbTtsText.Size = new System.Drawing.Size(568, 470);
            //
            // grpTtsSettings
            //
            this.grpTtsSettings.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.grpTtsSettings.Controls.Add(this.lblVoice);
            this.grpTtsSettings.Controls.Add(this.cmbVoice);
            this.grpTtsSettings.Controls.Add(this.lblRate);
            this.grpTtsSettings.Controls.Add(this.trkRate);
            this.grpTtsSettings.Controls.Add(this.lblVolume);
            this.grpTtsSettings.Controls.Add(this.trkVolume);
            this.grpTtsSettings.Location = new System.Drawing.Point(592, 6);
            this.grpTtsSettings.Name = "grpTtsSettings";
            this.grpTtsSettings.Size = new System.Drawing.Size(210, 222);
            this.grpTtsSettings.Text = "Ayarlar";
            //
            // lblVoice
            //
            this.lblVoice.AutoSize = true;
            this.lblVoice.Location = new System.Drawing.Point(10, 22);
            this.lblVoice.Name = "lblVoice";
            this.lblVoice.Text = "Ses:";
            //
            // cmbVoice
            //
            this.cmbVoice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVoice.Location = new System.Drawing.Point(10, 42);
            this.cmbVoice.Name = "cmbVoice";
            this.cmbVoice.Size = new System.Drawing.Size(190, 23);
            this.cmbVoice.SelectedIndexChanged += new System.EventHandler(this.cmbVoice_SelectedIndexChanged);
            //
            // lblRate
            //
            this.lblRate.AutoSize = true;
            this.lblRate.Location = new System.Drawing.Point(10, 76);
            this.lblRate.Name = "lblRate";
            this.lblRate.Text = "Hız: 0";
            //
            // trkRate
            //
            this.trkRate.Location = new System.Drawing.Point(6, 94);
            this.trkRate.Maximum = 10;
            this.trkRate.Minimum = -10;
            this.trkRate.Name = "trkRate";
            this.trkRate.Size = new System.Drawing.Size(196, 45);
            this.trkRate.TickFrequency = 2;
            this.trkRate.Scroll += new System.EventHandler(this.trkRate_Scroll);
            //
            // lblVolume
            //
            this.lblVolume.AutoSize = true;
            this.lblVolume.Location = new System.Drawing.Point(10, 144);
            this.lblVolume.Name = "lblVolume";
            this.lblVolume.Text = "Ses düzeyi: 100";
            //
            // trkVolume
            //
            this.trkVolume.Location = new System.Drawing.Point(6, 162);
            this.trkVolume.Maximum = 100;
            this.trkVolume.Name = "trkVolume";
            this.trkVolume.Size = new System.Drawing.Size(196, 45);
            this.trkVolume.TickFrequency = 10;
            this.trkVolume.Value = 100;
            this.trkVolume.Scroll += new System.EventHandler(this.trkVolume_Scroll);
            //
            // btnSpeak
            //
            this.btnSpeak.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSpeak.Location = new System.Drawing.Point(592, 240);
            this.btnSpeak.Name = "btnSpeak";
            this.btnSpeak.Size = new System.Drawing.Size(210, 34);
            this.btnSpeak.Text = "▶ Okut";
            this.btnSpeak.UseVisualStyleBackColor = true;
            this.btnSpeak.Click += new System.EventHandler(this.btnSpeak_Click);
            //
            // btnPause
            //
            this.btnPause.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPause.Location = new System.Drawing.Point(592, 280);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(210, 34);
            this.btnPause.Text = "❚❚ Duraklat";
            this.btnPause.UseVisualStyleBackColor = true;
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
            //
            // btnStopSpeak
            //
            this.btnStopSpeak.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnStopSpeak.Location = new System.Drawing.Point(592, 320);
            this.btnStopSpeak.Name = "btnStopSpeak";
            this.btnStopSpeak.Size = new System.Drawing.Size(210, 34);
            this.btnStopSpeak.Text = "■ Durdur";
            this.btnStopSpeak.UseVisualStyleBackColor = true;
            this.btnStopSpeak.Click += new System.EventHandler(this.btnStopSpeak_Click);
            //
            // btnClearTts
            //
            this.btnClearTts.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearTts.Location = new System.Drawing.Point(592, 360);
            this.btnClearTts.Name = "btnClearTts";
            this.btnClearTts.Size = new System.Drawing.Size(210, 34);
            this.btnClearTts.Text = "Temizle";
            this.btnClearTts.UseVisualStyleBackColor = true;
            this.btnClearTts.Click += new System.EventHandler(this.btnClearTts_Click);
            //
            // btnSaveTts
            //
            this.btnSaveTts.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaveTts.Location = new System.Drawing.Point(592, 400);
            this.btnSaveTts.Name = "btnSaveTts";
            this.btnSaveTts.Size = new System.Drawing.Size(210, 34);
            this.btnSaveTts.Text = "Metni Kaydet (.txt)";
            this.btnSaveTts.UseVisualStyleBackColor = true;
            this.btnSaveTts.Click += new System.EventHandler(this.btnSaveTts_Click);
            //
            // tabStt
            //
            this.tabStt.Controls.Add(this.lblRecognizer);
            this.tabStt.Controls.Add(this.cmbRecognizer);
            this.tabStt.Controls.Add(this.btnListen);
            this.tabStt.Controls.Add(this.btnStopListen);
            this.tabStt.Controls.Add(this.lblLevel);
            this.tabStt.Controls.Add(this.prgLevel);
            this.tabStt.Controls.Add(this.rtbSttText);
            this.tabStt.Controls.Add(this.lblResults);
            this.tabStt.Controls.Add(this.lstResults);
            this.tabStt.Controls.Add(this.lblHypothesis);
            this.tabStt.Controls.Add(this.btnClearStt);
            this.tabStt.Controls.Add(this.btnSaveStt);
            this.tabStt.Controls.Add(this.btnSttToTts);
            this.tabStt.Name = "tabStt";
            this.tabStt.Location = new System.Drawing.Point(4, 24);
            this.tabStt.Padding = new System.Windows.Forms.Padding(3);
            this.tabStt.Size = new System.Drawing.Size(812, 490);
            this.tabStt.Text = "Sesten Metne (Speech-to-Text)";
            this.tabStt.UseVisualStyleBackColor = true;
            //
            // lblRecognizer
            //
            this.lblRecognizer.AutoSize = true;
            this.lblRecognizer.Location = new System.Drawing.Point(12, 17);
            this.lblRecognizer.Name = "lblRecognizer";
            this.lblRecognizer.Text = "Tanıma dili:";
            //
            // cmbRecognizer
            //
            this.cmbRecognizer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRecognizer.Location = new System.Drawing.Point(90, 13);
            this.cmbRecognizer.Name = "cmbRecognizer";
            this.cmbRecognizer.Size = new System.Drawing.Size(170, 23);
            //
            // btnListen
            //
            this.btnListen.Location = new System.Drawing.Point(272, 9);
            this.btnListen.Name = "btnListen";
            this.btnListen.Size = new System.Drawing.Size(150, 32);
            this.btnListen.Text = "● Dinlemeye Başla";
            this.btnListen.UseVisualStyleBackColor = true;
            this.btnListen.Click += new System.EventHandler(this.btnListen_Click);
            //
            // btnStopListen
            //
            this.btnStopListen.Location = new System.Drawing.Point(428, 9);
            this.btnStopListen.Name = "btnStopListen";
            this.btnStopListen.Size = new System.Drawing.Size(110, 32);
            this.btnStopListen.Text = "■ Durdur";
            this.btnStopListen.UseVisualStyleBackColor = true;
            this.btnStopListen.Click += new System.EventHandler(this.btnStopListen_Click);
            //
            // lblLevel
            //
            this.lblLevel.AutoSize = true;
            this.lblLevel.Location = new System.Drawing.Point(552, 17);
            this.lblLevel.Name = "lblLevel";
            this.lblLevel.Text = "Mikrofon:";
            //
            // prgLevel
            //
            this.prgLevel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.prgLevel.Location = new System.Drawing.Point(615, 15);
            this.prgLevel.Name = "prgLevel";
            this.prgLevel.Size = new System.Drawing.Size(187, 20);
            //
            // rtbSttText
            //
            this.rtbSttText.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.rtbSttText.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.rtbSttText.Location = new System.Drawing.Point(12, 52);
            this.rtbSttText.Name = "rtbSttText";
            this.rtbSttText.Size = new System.Drawing.Size(480, 360);
            //
            // lblResults
            //
            this.lblResults.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblResults.AutoSize = true;
            this.lblResults.Location = new System.Drawing.Point(504, 52);
            this.lblResults.Name = "lblResults";
            this.lblResults.Text = "Tanıma sonuçları (zaman, güven):";
            //
            // lstResults
            //
            this.lstResults.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Right)));
            this.lstResults.HorizontalScrollbar = true;
            this.lstResults.IntegralHeight = false;
            this.lstResults.Location = new System.Drawing.Point(504, 72);
            this.lstResults.Name = "lstResults";
            this.lstResults.Size = new System.Drawing.Size(298, 340);
            //
            // lblHypothesis
            //
            this.lblHypothesis.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHypothesis.AutoEllipsis = true;
            this.lblHypothesis.ForeColor = System.Drawing.Color.DimGray;
            this.lblHypothesis.Location = new System.Drawing.Point(12, 418);
            this.lblHypothesis.Name = "lblHypothesis";
            this.lblHypothesis.Size = new System.Drawing.Size(790, 20);
            this.lblHypothesis.Text = "Duyulan: -";
            //
            // btnClearStt
            //
            this.btnClearStt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnClearStt.Location = new System.Drawing.Point(12, 446);
            this.btnClearStt.Name = "btnClearStt";
            this.btnClearStt.Size = new System.Drawing.Size(120, 34);
            this.btnClearStt.Text = "Temizle";
            this.btnClearStt.UseVisualStyleBackColor = true;
            this.btnClearStt.Click += new System.EventHandler(this.btnClearStt_Click);
            //
            // btnSaveStt
            //
            this.btnSaveStt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSaveStt.Location = new System.Drawing.Point(138, 446);
            this.btnSaveStt.Name = "btnSaveStt";
            this.btnSaveStt.Size = new System.Drawing.Size(150, 34);
            this.btnSaveStt.Text = "Metni Kaydet (.txt)";
            this.btnSaveStt.UseVisualStyleBackColor = true;
            this.btnSaveStt.Click += new System.EventHandler(this.btnSaveStt_Click);
            //
            // btnSttToTts
            //
            this.btnSttToTts.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSttToTts.Location = new System.Drawing.Point(294, 446);
            this.btnSttToTts.Name = "btnSttToTts";
            this.btnSttToTts.Size = new System.Drawing.Size(180, 34);
            this.btnSttToTts.Text = "Bu metni sesli okut →";
            this.btnSttToTts.UseVisualStyleBackColor = true;
            this.btnSttToTts.Click += new System.EventHandler(this.btnSttToTts_Click);
            //
            // statusStrip
            //
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.lblActive,
                this.lblInfo});
            this.statusStrip.Name = "statusStrip";
            //
            // lblActive
            //
            this.lblActive.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblActive.Name = "lblActive";
            this.lblActive.Text = "Aktif işlem: yok";
            //
            // lblInfo
            //
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Spring = true;
            this.lblInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(820, 540);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.statusStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(800, 520);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "YMH219 - Speech-to-Text / Text-to-Speech";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.tabControl.ResumeLayout(false);
            this.tabTts.ResumeLayout(false);
            this.grpTtsSettings.ResumeLayout(false);
            this.grpTtsSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkVolume)).EndInit();
            this.tabStt.ResumeLayout(false);
            this.tabStt.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabTts;
        private System.Windows.Forms.RichTextBox rtbTtsText;
        private System.Windows.Forms.GroupBox grpTtsSettings;
        private System.Windows.Forms.Label lblVoice;
        private System.Windows.Forms.ComboBox cmbVoice;
        private System.Windows.Forms.Label lblRate;
        private System.Windows.Forms.TrackBar trkRate;
        private System.Windows.Forms.Label lblVolume;
        private System.Windows.Forms.TrackBar trkVolume;
        private System.Windows.Forms.Button btnSpeak;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Button btnStopSpeak;
        private System.Windows.Forms.Button btnClearTts;
        private System.Windows.Forms.Button btnSaveTts;
        private System.Windows.Forms.TabPage tabStt;
        private System.Windows.Forms.Label lblRecognizer;
        private System.Windows.Forms.ComboBox cmbRecognizer;
        private System.Windows.Forms.Button btnListen;
        private System.Windows.Forms.Button btnStopListen;
        private System.Windows.Forms.Label lblLevel;
        private System.Windows.Forms.ProgressBar prgLevel;
        private System.Windows.Forms.RichTextBox rtbSttText;
        private System.Windows.Forms.Label lblResults;
        private System.Windows.Forms.ListBox lstResults;
        private System.Windows.Forms.Label lblHypothesis;
        private System.Windows.Forms.Button btnClearStt;
        private System.Windows.Forms.Button btnSaveStt;
        private System.Windows.Forms.Button btnSttToTts;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblActive;
        private System.Windows.Forms.ToolStripStatusLabel lblInfo;
    }
}
