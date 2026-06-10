using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Windows.Media.Imaging;
using System.IO;
using Microsoft.Win32;

namespace Lab12
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer;
        private const double CX = 200, CY = 200, R = 180;

        // Стрілки
        private Line hourHand, minuteHand, secondHand;

        public MainWindow()
        {
            InitializeComponent();
            DrawStaticParts();
            CreateHands();

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();

            UpdateHands(DateTime.Now);
        }

        private void DrawStaticParts()
        {
            // Зовнішнє коло циферблату (тінь)
            var shadow = new Ellipse
            {
                Width = R * 2 + 10, Height = R * 2 + 10,
                Fill = new SolidColorBrush(Color.FromRgb(30, 30, 46)),
                Stroke = new SolidColorBrush(Color.FromRgb(137, 180, 250)),
                StrokeThickness = 4
            };
            Canvas.SetLeft(shadow, CX - R - 5);
            Canvas.SetTop(shadow, CY - R - 5);
            canvas.Children.Add(shadow);

            // Основне коло циферблату
            var face = new Ellipse
            {
                Width = R * 2, Height = R * 2,
                Fill = new SolidColorBrush(Color.FromRgb(24, 24, 37)),
                Stroke = new SolidColorBrush(Color.FromRgb(203, 166, 247)),
                StrokeThickness = 3
            };
            Canvas.SetLeft(face, CX - R);
            Canvas.SetTop(face, CY - R);
            canvas.Children.Add(face);

            // Поділки та цифри
            for (int i = 0; i < 60; i++)
            {
                double angle = i * 6 * Math.PI / 180;
                bool isHour = i % 5 == 0;
                double rOuter = R - 5;
                double rInner = isHour ? R - 22 : R - 12;

                var tick = new Line
                {
                    X1 = CX + rOuter * Math.Sin(angle),
                    Y1 = CY - rOuter * Math.Cos(angle),
                    X2 = CX + rInner * Math.Sin(angle),
                    Y2 = CY - rInner * Math.Cos(angle),
                    Stroke = isHour
                        ? new SolidColorBrush(Color.FromRgb(203, 166, 247))
                        : new SolidColorBrush(Color.FromRgb(108, 112, 134)),
                    StrokeThickness = isHour ? 2.5 : 1
                };
                canvas.Children.Add(tick);

                // Цифри годин
                if (isHour)
                {
                    int hour = i / 5 == 0 ? 12 : i / 5;
                    double rNum = R - 38;
                    var tb = new TextBlock
                    {
                        Text = hour.ToString(),
                        Foreground = new SolidColorBrush(Color.FromRgb(205, 214, 244)),
                        FontSize = 16,
                        FontWeight = FontWeights.Bold,
                        FontFamily = new FontFamily("Segoe UI")
                    };
                    tb.Measure(new Size(40, 30));
                    double tx = CX + rNum * Math.Sin(angle) - 10;
                    double ty = CY - rNum * Math.Cos(angle) - 10;
                    Canvas.SetLeft(tb, tx);
                    Canvas.SetTop(tb, ty);
                    canvas.Children.Add(tb);
                }
            }
        }

        private void CreateHands()
        {
            // Годинна стрілка
            hourHand = new Line
            {
                Stroke = new SolidColorBrush(Color.FromRgb(205, 214, 244)),
                StrokeThickness = 6,
                StrokeLineCap = PenLineCap.Round,
                X1 = CX, Y1 = CY
            };
            canvas.Children.Add(hourHand);

            // Хвилинна стрілка
            minuteHand = new Line
            {
                Stroke = new SolidColorBrush(Color.FromRgb(137, 220, 235)),
                StrokeThickness = 4,
                StrokeLineCap = PenLineCap.Round,
                X1 = CX, Y1 = CY
            };
            canvas.Children.Add(minuteHand);

            // Секундна стрілка
            secondHand = new Line
            {
                Stroke = new SolidColorBrush(Color.FromRgb(243, 139, 168)),
                StrokeThickness = 2,
                StrokeLineCap = PenLineCap.Round,
                X1 = CX, Y1 = CY
            };
            canvas.Children.Add(secondHand);

            // Центральна крапка
            var dot = new Ellipse
            {
                Width = 12, Height = 12,
                Fill = new SolidColorBrush(Color.FromRgb(243, 139, 168))
            };
            Canvas.SetLeft(dot, CX - 6);
            Canvas.SetTop(dot, CY - 6);
            canvas.Children.Add(dot);
        }

        private void UpdateHands(DateTime t)
        {
            double hAngle = ((t.Hour % 12) + t.Minute / 60.0) * 30 * Math.PI / 180;
            double mAngle = (t.Minute + t.Second / 60.0) * 6 * Math.PI / 180;
            double sAngle = t.Second * 6 * Math.PI / 180;

            double hLen = R * 0.55;
            double mLen = R * 0.78;
            double sLen = R * 0.85;

            hourHand.X2 = CX + hLen * Math.Sin(hAngle);
            hourHand.Y2 = CY - hLen * Math.Cos(hAngle);

            minuteHand.X2 = CX + mLen * Math.Sin(mAngle);
            minuteHand.Y2 = CY - mLen * Math.Cos(mAngle);

            secondHand.X2 = CX + sLen * Math.Sin(sAngle);
            secondHand.Y2 = CY - sLen * Math.Cos(sAngle);
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            UpdateHands(DateTime.Now);
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new SaveFileDialog
            {
                Filter = "PNG Image|*.png",
                FileName = "clock.png"
            };
            if (dlg.ShowDialog() == true)
            {
                var rtb = new RenderTargetBitmap(
                    (int)canvas.ActualWidth, (int)canvas.ActualHeight,
                    96, 96, PixelFormats.Pbgra32);
                rtb.Render(canvas);

                var encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(rtb));
                using var stream = File.Create(dlg.FileName);
                encoder.Save(stream);
                MessageBox.Show("Збережено: " + dlg.FileName);
            }
        }
    }
}
