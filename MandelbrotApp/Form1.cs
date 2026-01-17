using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Diagnostics;

namespace MandelbrotApp
{
    public partial class Form1 : Form
    {
        [DllImport("mandelbrot.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void GenerateMandelbrot(
            IntPtr buffer,
            int width,
            int height,
            double centerX,
            double centerY,
            double zoom,
            int maxIterations
        );

        private Bitmap _bmp;
        private int[] _pixelData;
        private GCHandle _pixelHandle;

        private double _zoom = 1.0;
        private double _targetX = -0.7436438870371587;
        private double _targetY = 0.1318259042053119;
        private int _maxIter = 100;

        private Stopwatch _stopwatch = new Stopwatch();
        private int _frameCount = 0;
        private double _currentFps = 0;

        public Form1()
        {
            InitializeComponent();

            this.Text = "C# Host <-> C Calculation";
            this.Size = new Size(800, 600);
            this.DoubleBuffered = true;

            InitBuffer();

            this.Resize += (s, e) => InitBuffer();
            Application.Idle += HandleApplicationIdle;
            _stopwatch.Start();
        }

        private void InitBuffer()
        {
            if (this.ClientSize.Width <= 0 || this.ClientSize.Height <= 0) return;

            if (_bmp != null) _bmp.Dispose();
            if (_pixelHandle.IsAllocated) _pixelHandle.Free();

            _pixelData = new int[this.ClientSize.Width * this.ClientSize.Height];
            _pixelHandle = GCHandle.Alloc(_pixelData, GCHandleType.Pinned);

            _bmp = new Bitmap(
                this.ClientSize.Width,
                this.ClientSize.Height,
                this.ClientSize.Width * 4,
                PixelFormat.Format32bppPArgb,
                _pixelHandle.AddrOfPinnedObject()
            );
        }

        private void HandleApplicationIdle(object sender, EventArgs e)
        {
            while (IsApplicationIdle())
            {
                _zoom *= 1.01;
                _maxIter = 100 + (int)(Math.Log(_zoom) * 15);

                Render();

                _frameCount++;
                if (_stopwatch.ElapsedMilliseconds >= 1000)
                {
                    _currentFps = _frameCount * 1000.0 / _stopwatch.ElapsedMilliseconds;
                    _frameCount = 0;
                    _stopwatch.Restart();
                }
            }
        }

        private void Render()
        {
            if (_bmp == null) return;

            GenerateMandelbrot(
                _pixelHandle.AddrOfPinnedObject(),
                this.ClientSize.Width,
                this.ClientSize.Height,
                _targetX,
                _targetY,
                _zoom,
                _maxIter
            );

            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (_bmp != null)
            {
                e.Graphics.DrawImage(_bmp, 0, 0);
                string status = $"FPS: {_currentFps:0.0}\nZoom: {_zoom:E2}";
                e.Graphics.DrawString(status, new Font("Consolas", 14), Brushes.Lime, 10, 10);
            }
        }

        [DllImport("user32.dll")]
        private static extern bool PeekMessage(out NativeMessage lpMsg, IntPtr hWnd, uint wMsgFilterMin, uint wMsgFilterMax, uint wRemoveMsg);

        private bool IsApplicationIdle()
        {
            NativeMessage result;
            return !PeekMessage(out result, IntPtr.Zero, 0, 0, 0);
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct NativeMessage { public IntPtr Handle; public uint Message; public IntPtr WParameter; public IntPtr LParameter; public uint Time; public Point Location; }
    }
}