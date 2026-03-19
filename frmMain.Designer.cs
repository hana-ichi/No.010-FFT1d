namespace Fft1dStudy
{
    partial class frmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblCutoff = new Label();
            lblFactor = new Label();
            picOrg = new PictureBox();
            picFFT = new PictureBox();
            nudCutoff = new NumericUpDown();
            btnGenerate = new Button();
            nudFactor = new NumericUpDown();
            nudSamples = new NumericUpDown();
            lblSamples = new Label();
            picIFFT = new PictureBox();
            radSignalNoise = new RadioButton();
            radSignal = new RadioButton();
            radNoise = new RadioButton();
            chkRandom = new CheckBox();
            lblFFT = new Label();
            lblIFFT = new Label();
            chkNoise50 = new CheckBox();
            chkFreq100 = new CheckBox();
            lblOrg = new Label();
            nudOffset = new NumericUpDown();
            lblOffset = new Label();
            panel1 = new Panel();
            chkSignal10 = new CheckBox();
            nudSignal10 = new NumericUpDown();
            nudRandom = new NumericUpDown();
            nudNoise100 = new NumericUpDown();
            nudNoise50 = new NumericUpDown();
            panel2 = new Panel();
            ((System.ComponentModel.ISupportInitialize)picOrg).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picFFT).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCutoff).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudFactor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSamples).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picIFFT).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudOffset).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSignal10).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudRandom).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudNoise100).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudNoise50).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // lblCutoff
            // 
            lblCutoff.AutoSize = true;
            lblCutoff.Location = new Point(51, 18);
            lblCutoff.Name = "lblCutoff";
            lblCutoff.Size = new Size(49, 20);
            lblCutoff.TabIndex = 0;
            lblCutoff.Text = "Cutoff";
            // 
            // lblFactor
            // 
            lblFactor.AutoSize = true;
            lblFactor.Location = new Point(51, 51);
            lblFactor.Name = "lblFactor";
            lblFactor.Size = new Size(49, 20);
            lblFactor.TabIndex = 1;
            lblFactor.Text = "Factor";
            // 
            // picOrg
            // 
            picOrg.BorderStyle = BorderStyle.FixedSingle;
            picOrg.Location = new Point(12, 12);
            picOrg.Name = "picOrg";
            picOrg.Size = new Size(580, 130);
            picOrg.TabIndex = 2;
            picOrg.TabStop = false;
            // 
            // picFFT
            // 
            picFFT.BorderStyle = BorderStyle.FixedSingle;
            picFFT.Location = new Point(12, 160);
            picFFT.Name = "picFFT";
            picFFT.Size = new Size(580, 130);
            picFFT.TabIndex = 3;
            picFFT.TabStop = false;
            // 
            // nudCutoff
            // 
            nudCutoff.Location = new Point(106, 16);
            nudCutoff.Maximum = new decimal(new int[] { 512, 0, 0, 0 });
            nudCutoff.Name = "nudCutoff";
            nudCutoff.Size = new Size(61, 27);
            nudCutoff.TabIndex = 4;
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(34, 194);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(133, 36);
            btnGenerate.TabIndex = 5;
            btnGenerate.Text = "Generate";
            btnGenerate.UseVisualStyleBackColor = true;
            // 
            // nudFactor
            // 
            nudFactor.Location = new Point(106, 49);
            nudFactor.Maximum = new decimal(new int[] { 4, 0, 0, 0 });
            nudFactor.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudFactor.Name = "nudFactor";
            nudFactor.Size = new Size(61, 27);
            nudFactor.TabIndex = 6;
            nudFactor.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // nudSamples
            // 
            nudSamples.Increment = new decimal(new int[] { 2, 0, 0, 0 });
            nudSamples.Location = new Point(106, 128);
            nudSamples.Maximum = new decimal(new int[] { 256, 0, 0, 0 });
            nudSamples.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            nudSamples.Name = "nudSamples";
            nudSamples.Size = new Size(61, 27);
            nudSamples.TabIndex = 8;
            nudSamples.Value = new decimal(new int[] { 256, 0, 0, 0 });
            // 
            // lblSamples
            // 
            lblSamples.AutoSize = true;
            lblSamples.Location = new Point(35, 130);
            lblSamples.Name = "lblSamples";
            lblSamples.Size = new Size(65, 20);
            lblSamples.TabIndex = 7;
            lblSamples.Text = "Samples";
            // 
            // picIFFT
            // 
            picIFFT.BorderStyle = BorderStyle.FixedSingle;
            picIFFT.Location = new Point(12, 308);
            picIFFT.Name = "picIFFT";
            picIFFT.Size = new Size(580, 130);
            picIFFT.TabIndex = 9;
            picIFFT.TabStop = false;
            // 
            // radSignalNoise
            // 
            radSignalNoise.AutoSize = true;
            radSignalNoise.Checked = true;
            radSignalNoise.Location = new Point(598, 40);
            radSignalNoise.Name = "radSignalNoise";
            radSignalNoise.Size = new Size(59, 24);
            radSignalNoise.TabIndex = 10;
            radSignalNoise.TabStop = true;
            radSignalNoise.Text = "S+N";
            radSignalNoise.UseVisualStyleBackColor = true;
            // 
            // radSignal
            // 
            radSignal.AutoSize = true;
            radSignal.Location = new Point(598, 70);
            radSignal.Name = "radSignal";
            radSignal.Size = new Size(38, 24);
            radSignal.TabIndex = 11;
            radSignal.Text = "S";
            radSignal.UseVisualStyleBackColor = true;
            // 
            // radNoise
            // 
            radNoise.AutoSize = true;
            radNoise.Location = new Point(598, 100);
            radNoise.Name = "radNoise";
            radNoise.Size = new Size(41, 24);
            radNoise.TabIndex = 12;
            radNoise.Text = "N";
            radNoise.UseVisualStyleBackColor = true;
            // 
            // chkRandom
            // 
            chkRandom.AutoSize = true;
            chkRandom.Checked = true;
            chkRandom.CheckState = CheckState.Checked;
            chkRandom.Location = new Point(13, 92);
            chkRandom.Name = "chkRandom";
            chkRandom.Size = new Size(87, 24);
            chkRandom.TabIndex = 14;
            chkRandom.Text = "Random";
            chkRandom.UseVisualStyleBackColor = true;
            // 
            // lblFFT
            // 
            lblFFT.AutoSize = true;
            lblFFT.Font = new Font("Yu Gothic UI", 9F, FontStyle.Bold);
            lblFFT.ForeColor = Color.Red;
            lblFFT.Location = new Point(285, 161);
            lblFFT.Name = "lblFFT";
            lblFFT.Size = new Size(33, 20);
            lblFFT.TabIndex = 15;
            lblFFT.Text = "FFT";
            // 
            // lblIFFT
            // 
            lblIFFT.AutoSize = true;
            lblIFFT.Font = new Font("Yu Gothic UI", 9F, FontStyle.Bold);
            lblIFFT.ForeColor = Color.Green;
            lblIFFT.Location = new Point(285, 309);
            lblIFFT.Name = "lblIFFT";
            lblIFFT.Size = new Size(37, 20);
            lblIFFT.TabIndex = 16;
            lblIFFT.Text = "IFFT";
            // 
            // chkNoise50
            // 
            chkNoise50.AutoSize = true;
            chkNoise50.Checked = true;
            chkNoise50.CheckState = CheckState.Checked;
            chkNoise50.Location = new Point(13, 44);
            chkNoise50.Name = "chkNoise50";
            chkNoise50.Size = new Size(85, 24);
            chkNoise50.TabIndex = 17;
            chkNoise50.Text = "Noise50";
            chkNoise50.UseVisualStyleBackColor = true;
            // 
            // chkFreq100
            // 
            chkFreq100.AutoSize = true;
            chkFreq100.Checked = true;
            chkFreq100.CheckState = CheckState.Checked;
            chkFreq100.Location = new Point(13, 68);
            chkFreq100.Name = "chkFreq100";
            chkFreq100.Size = new Size(93, 24);
            chkFreq100.TabIndex = 18;
            chkFreq100.Text = "Noise100";
            chkFreq100.UseVisualStyleBackColor = true;
            // 
            // lblOrg
            // 
            lblOrg.AutoSize = true;
            lblOrg.Font = new Font("Yu Gothic UI", 9F, FontStyle.Bold);
            lblOrg.ForeColor = Color.Blue;
            lblOrg.Location = new Point(285, 13);
            lblOrg.Name = "lblOrg";
            lblOrg.Size = new Size(39, 20);
            lblOrg.TabIndex = 21;
            lblOrg.Text = "ORG";
            // 
            // nudOffset
            // 
            nudOffset.Location = new Point(106, 161);
            nudOffset.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            nudOffset.Minimum = new decimal(new int[] { 5, 0, 0, int.MinValue });
            nudOffset.Name = "nudOffset";
            nudOffset.Size = new Size(61, 27);
            nudOffset.TabIndex = 23;
            // 
            // lblOffset
            // 
            lblOffset.AutoSize = true;
            lblOffset.Location = new Point(52, 163);
            lblOffset.Name = "lblOffset";
            lblOffset.Size = new Size(48, 20);
            lblOffset.TabIndex = 22;
            lblOffset.Text = "Offset";
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(chkSignal10);
            panel1.Controls.Add(nudSignal10);
            panel1.Controls.Add(nudRandom);
            panel1.Controls.Add(nudNoise100);
            panel1.Controls.Add(nudNoise50);
            panel1.Controls.Add(btnGenerate);
            panel1.Controls.Add(nudOffset);
            panel1.Controls.Add(lblSamples);
            panel1.Controls.Add(lblOffset);
            panel1.Controls.Add(nudSamples);
            panel1.Controls.Add(chkRandom);
            panel1.Controls.Add(chkNoise50);
            panel1.Controls.Add(chkFreq100);
            panel1.Location = new Point(666, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(186, 245);
            panel1.TabIndex = 24;
            // 
            // chkSignal10
            // 
            chkSignal10.AutoSize = true;
            chkSignal10.Checked = true;
            chkSignal10.CheckState = CheckState.Checked;
            chkSignal10.Location = new Point(13, 18);
            chkSignal10.Name = "chkSignal10";
            chkSignal10.Size = new Size(88, 24);
            chkSignal10.TabIndex = 31;
            chkSignal10.Text = "Signal10";
            chkSignal10.UseVisualStyleBackColor = true;
            // 
            // nudSignal10
            // 
            nudSignal10.DecimalPlaces = 1;
            nudSignal10.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            nudSignal10.Location = new Point(106, 17);
            nudSignal10.Maximum = new decimal(new int[] { 10, 0, 0, 65536 });
            nudSignal10.Minimum = new decimal(new int[] { 5, 0, 0, 65536 });
            nudSignal10.Name = "nudSignal10";
            nudSignal10.Size = new Size(61, 27);
            nudSignal10.TabIndex = 30;
            nudSignal10.Value = new decimal(new int[] { 10, 0, 0, 65536 });
            // 
            // nudRandom
            // 
            nudRandom.DecimalPlaces = 1;
            nudRandom.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            nudRandom.Location = new Point(106, 91);
            nudRandom.Maximum = new decimal(new int[] { 5, 0, 0, 65536 });
            nudRandom.Name = "nudRandom";
            nudRandom.Size = new Size(61, 27);
            nudRandom.TabIndex = 28;
            nudRandom.Value = new decimal(new int[] { 1, 0, 0, 65536 });
            // 
            // nudNoise100
            // 
            nudNoise100.DecimalPlaces = 1;
            nudNoise100.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            nudNoise100.Location = new Point(106, 67);
            nudNoise100.Maximum = new decimal(new int[] { 5, 0, 0, 65536 });
            nudNoise100.Name = "nudNoise100";
            nudNoise100.Size = new Size(61, 27);
            nudNoise100.TabIndex = 27;
            nudNoise100.Value = new decimal(new int[] { 3, 0, 0, 65536 });
            // 
            // nudNoise50
            // 
            nudNoise50.DecimalPlaces = 1;
            nudNoise50.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            nudNoise50.Location = new Point(106, 43);
            nudNoise50.Maximum = new decimal(new int[] { 5, 0, 0, 65536 });
            nudNoise50.Name = "nudNoise50";
            nudNoise50.Size = new Size(61, 27);
            nudNoise50.TabIndex = 26;
            nudNoise50.Value = new decimal(new int[] { 3, 0, 0, 65536 });
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(nudFactor);
            panel2.Controls.Add(nudCutoff);
            panel2.Controls.Add(lblFactor);
            panel2.Controls.Add(lblCutoff);
            panel2.Location = new Point(666, 263);
            panel2.Name = "panel2";
            panel2.Size = new Size(186, 93);
            panel2.TabIndex = 25;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(896, 450);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(lblOrg);
            Controls.Add(lblIFFT);
            Controls.Add(lblFFT);
            Controls.Add(radNoise);
            Controls.Add(radSignal);
            Controls.Add(radSignalNoise);
            Controls.Add(picIFFT);
            Controls.Add(picFFT);
            Controls.Add(picOrg);
            Name = "frmMain";
            Text = "FFT1d study";
            ((System.ComponentModel.ISupportInitialize)picOrg).EndInit();
            ((System.ComponentModel.ISupportInitialize)picFFT).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCutoff).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudFactor).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSamples).EndInit();
            ((System.ComponentModel.ISupportInitialize)picIFFT).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudOffset).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSignal10).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudRandom).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudNoise100).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudNoise50).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCutoff;
        private Label lblFactor;
        private PictureBox picOrg;
        private PictureBox picFFT;
        private NumericUpDown nudCutoff;
        private Button btnGenerate;
        private NumericUpDown nudFactor;
        private NumericUpDown nudSamples;
        private Label lblSamples;
        private PictureBox picIFFT;
        private RadioButton radSignalNoise;
        private RadioButton radSignal;
        private RadioButton radNoise;
        private CheckBox chkRandom;
        private Label lblFFT;
        private Label lblIFFT;
        private CheckBox chkNoise50;
        private CheckBox chkFreq100;
        private Label lblOrg;
        private NumericUpDown nudOffset;
        private Label lblOffset;
        private Panel panel1;
        private Panel panel2;
        private NumericUpDown nudNoise50;
        private NumericUpDown nudRandom;
        private NumericUpDown nudNoise100;
        private CheckBox chkSignal10;
        private NumericUpDown nudSignal10;
    }
}
