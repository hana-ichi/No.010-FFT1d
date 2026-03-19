using System.Numerics;
using MathNet.Numerics.IntegralTransforms;

namespace Fft1dStudy
{
    public partial class frmMain : Form
    {
        private double[]? _orgData;
        private double[]? _signal;
        private double[]? _noise;

        public frmMain()
        {
            InitializeComponent();

            // イベントハンドラ
            chkSignal10.CheckedChanged += btnGenerate_Click;
            chkNoise50.CheckedChanged += btnGenerate_Click;
            chkFreq100.CheckedChanged += btnGenerate_Click;
            chkRandom.CheckedChanged += btnGenerate_Click;
            nudSignal10.ValueChanged += btnGenerate_Click;
            nudNoise50.ValueChanged += btnGenerate_Click;
            nudNoise100.ValueChanged += btnGenerate_Click;
            nudRandom.ValueChanged += btnGenerate_Click;
            nudSamples.ValueChanged += btnGenerate_Click;
            nudOffset.ValueChanged += btnGenerate_Click;
            btnGenerate.Click += btnGenerate_Click;
            nudCutoff.ValueChanged += Execute;
            nudFactor.ValueChanged += Execute;
            radSignalNoise.CheckedChanged += Execute;
            radSignal.CheckedChanged += Execute;
            radNoise.CheckedChanged += Execute;
        }

        // 正弦波信号(Freq.10) + 正弦波ノイズ(Freq.50, Freq.100) + ランダムノイズ
        private void btnGenerate_Click(Object? sendr, EventArgs? e)
        {
            var nSample = (int)nudSamples.Value;
            var signal10Gain = (double)nudSignal10.Value;
            var noise50Gain = (double)nudNoise50.Value;
            var noise100Gain = (double)nudNoise100.Value;
            var randomGain = (double)nudRandom.Value;
            var offset = (double)nudOffset.Value;
            _orgData = new double[nSample];
            _signal = new double[nSample];
            _noise = new double[nSample];
            var rand = new Random();

            for (int i = 0; i < nSample; i++)
            {
                var t = (double)i / nSample;
                _signal[i] = chkSignal10.Checked ? Math.Sin(2 * Math.PI * 10 * t) * signal10Gain+ offset : 0;
                _noise[i] = chkNoise50.Checked ? Math.Sin(2 * Math.PI * 50 * t) * noise50Gain + offset : 0;
                _noise[i] += chkFreq100.Checked ? Math.Sin(2 * Math.PI * 100 * t) * noise100Gain + offset : 0;
                _noise[i] += chkRandom.Checked ? (rand.NextDouble() * 2 - 1.0) * randomGain + offset: 0;
                _orgData[i] = _signal[i] + _noise[i];
            }

            nudCutoff.Maximum = nSample / 2;
            Execute(sendr, e);
        }

        // FFT、LPF、外挿、逆FFT、グラグ表示
        private void Execute(Object? sender, EventArgs? e)
        {
            if (_orgData is null || _signal is null || _noise is null) return;

            // サンプル数が変わったら波形を作りなおす
            if (sender == nudSamples || sender == btnGenerate)
            {
                btnGenerate_Click(null, null);
                nudCutoff.Maximum = nudSamples.Value / 2;
            }

            // パラメータの取得
            var nSample = (int)nudSamples.Value;
            var cutoff = (double)nudCutoff.Value;
            var factor = (int)nudFactor.Value;
            int nHalf = nSample / 2;
            int nPad = nSample * factor;
            var padData = new Complex[nPad]; // 外挿用

            // FFT実行
            var fftData = _orgData.Select(d => new Complex(d, 0)).ToArray();
            Fourier.Forward(fftData, FourierOptions.Matlab);

            // 外挿（ゼロパディング）とローパスフィルタ
            for (int i = 0; i < nSample; i++)
            {
                // カットオフ以上ならゼロにする
                int index = i <= nHalf ? i : nSample - i;
                var val = index <= cutoff ? fftData[i] : Complex.Zero;

                // 外挿（ナイキスト成分は半分に分けて両端へ）
                if (i < nHalf) padData[i] = val;
                else if (i == nHalf) padData[i] = padData[nPad - i] = val / 2.0;
                else padData[nPad - nSample + i] = val;
            }

            // 表示用データ
            var padAmp = padData.Select(c => c.Magnitude).ToArray();

            // IFFT
            Fourier.Inverse(padData, FourierOptions.Matlab);

            // factor倍して振幅を補正
            double[] ifftData = padData.Select(c => c.Real * factor).ToArray();

            // 結果の表示
            if (radSignalNoise.Checked) DrawWaveform(picOrg, _orgData, Color.Blue);
            if (radSignal.Checked) DrawWaveform(picOrg, _signal, Color.Blue);
            if (radNoise.Checked) DrawWaveform(picOrg, _noise, Color.Blue);
            DrawWaveform(picFFT, padAmp, Color.Red, true);
            DrawWaveform(picIFFT, ifftData, Color.Green);
        }

        // PictureBoxにグラフを表示
        private void DrawWaveform(PictureBox pic, double[] data, Color color, bool isFft = false)
        {
            if (data == null || data.Length < 2) return;

            int w = pic.Width;
            int h = pic.Height;
            var bmp = new Bitmap(w, h);

            using (var g = Graphics.FromImage(bmp))
            {
                // SmoothingMode設定
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.White);

                // FFTの振幅調整（データはコピーして使う）
                var copyData = data.ToArray();
                if (isFft)
                {
                    copyData[0] /=  2.0;
                    copyData[copyData.Length / 2] /=  2.0;
                }

                // データの最大・最小を取得（スケーリング用）
                var max = copyData.Max();
                var min = copyData.Min();
                var range = max - min;
                if (range <= 0) range = 1.0;

                // 配列確保、マージン計算
                var points = new PointF[copyData.Length];
                float marginX = 10f;
                float marginY = h * 0.1f;

                // 描画ポイント計算
                for (int i = 0; i < copyData.Length; i++)
                {
                    float x = (float)i / (copyData.Length - 1) * (w - marginX * 2) + marginX;
                    float y = (float)(h - (copyData[i] - min) / range * h);
                    y = y * 0.8f + marginY;
                    points[i] = new PointF(x, y);
                }

                // ライン
                using (Pen pen = new Pen(color, 1f))
                {
                    g.DrawLines(pen, points);
                }

                // 点
                var radius = 3f;
                using (var brush = new SolidBrush(color))
                {
                    for (int i = 0; i < points.Length; i++)
                    {
                        if (!isFft || copyData[i] != 0.0) // fftの時データ０なら点なし
                        {
                            var p = points[i];
                            g.FillEllipse(brush, p.X - radius, p.Y - radius, radius * 2, radius * 2);
                        }
                    }
                }

                // 中心線
                if (!isFft)
                {
                    using (var grayPen = new Pen(Color.LightGray, 1f))
                    {
                        float yZero = (float)(h - (0 - min) / range * h) * 0.8f + marginY;
                        if (yZero >= 0 && yZero <= h)
                            g.DrawLine(grayPen, 0, yZero, w, yZero);
                    }
                }
            }

            pic.Image?.Dispose();
            pic.Image = bmp;
        }
    }
}