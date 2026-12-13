using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;

namespace Lab3
{
    public partial class Form1 : Form
    {
        private const string DefaultAlphabet =
            "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

        private ImageProcessor processor = new ImageProcessor();
        private FontFamily templateFont = new FontFamily("Arial");

        private Capture capture;
        private bool cameraRunning = false;
        private Image<Bgr, byte> shownImage;

        public Form1()
        {
            InitializeComponent();
            textBoxAlphabet.Text = DefaultAlphabet;
            btnFont.Text = "Шрифт шаблонов: " + templateFont.Name;
            GenerateTemplates();
        }

        // ---------------------------------------------------------------
        // Шаблоны: генерируются по выбранному шрифту для заданного алфавита
        // ---------------------------------------------------------------
        private void GenerateTemplates()
        {
            Cursor = Cursors.WaitCursor;

            // Изображения шаблонов сохраняются в папку templates рядом с программой
            string dir = System.IO.Path.Combine(Application.StartupPath, "templates");
            System.IO.Directory.CreateDirectory(dir);
            TemplateGenerator.DebugDir = dir;

            processor.Templates = TemplateGenerator.Generate(textBoxAlphabet.Text, templateFont,
                                                             processor.EqualizeLength);
            Cursor = Cursors.Default;
            labelTemplates.Text = "Шаблонов: " + processor.Templates.Count;
        }

        private void btnFont_Click(object sender, EventArgs e)
        {
            FontDialog dlg = new FontDialog();
            dlg.Font = new Font(templateFont, 12);
            dlg.ShowEffects = false;
            if (dlg.ShowDialog() != DialogResult.OK)
                return;

            templateFont = dlg.Font.FontFamily;
            btnFont.Text = "Шрифт шаблонов: " + templateFont.Name;
            GenerateTemplates();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            GenerateTemplates();
        }

        // ---------------------------------------------------------------
        // Режим 1: распознавание текста на изображении из файла
        // ---------------------------------------------------------------
        private void btnImage_Click(object sender, EventArgs e)
        {
            StopCamera();

            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp|Все файлы|*.*";
            if (dlg.ShowDialog() != DialogResult.OK)
                return;

            Image<Bgr, byte> image = new Image<Bgr, byte>(dlg.FileName);

            // Маленькие картинки (мелкий текст) увеличиваем: иначе соседние
            // буквы сливаются при бинаризации, а контуры теряют форму
            int maxSide = Math.Max(image.Width, image.Height);
            if (maxSide < 800)
            {
                double scale = Math.Min(4.0, 1000.0 / maxSide);
                Image<Bgr, byte> big = image.Resize(scale, INTER.CV_INTER_CUBIC);
                image.Dispose();
                image = big;
            }

            using (image)
                Recognize(image);
        }

        // ---------------------------------------------------------------
        // Режим 2: распознавание текста с веб-камеры
        // ---------------------------------------------------------------
        private void btnCamera_Click(object sender, EventArgs e)
        {
            if (cameraRunning)
            {
                StopCamera();
                return;
            }

            try
            {
                capture = new Capture();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось подключиться к веб-камере.\n\n" + ex.Message,
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                capture = null;
                return;
            }

            Application.Idle += ProcessFrame;
            cameraRunning = true;
            btnCamera.Text = "Выключить камеру";
        }

        private void ProcessFrame(object sender, EventArgs e)
        {
            if (capture == null)
                return;

            Image<Bgr, byte> frame = capture.QueryFrame();
            if (frame != null)
                Recognize(frame);
        }

        private void StopCamera()
        {
            if (!cameraRunning)
                return;

            Application.Idle -= ProcessFrame;
            if (capture != null)
            {
                capture.Dispose();
                capture = null;
            }
            cameraRunning = false;
            btnCamera.Text = "Включить камеру";
        }

        // ---------------------------------------------------------------
        // Распознавание и вывод результата
        // ---------------------------------------------------------------
        private void Recognize(Image<Bgr, byte> image)
        {
            Stopwatch watch = Stopwatch.StartNew();
            processor.ProcessImage(image);
            watch.Stop();

            Image<Bgr, byte> result = image.Copy();

            // Все найденные контуры — зелёным
            if (checkBoxContours.Checked)
                foreach (Sample s in processor.Samples)
                    result.DrawPolyline(s.Points, true, new Bgr(0, 200, 0), 1);

            // Распознанные символы — красная рамка
            foreach (FoundTemplateDesc f in processor.FoundTemplates)
                result.Draw(f.Sample.Rect, new Bgr(0, 0, 255), 2);

            // Подписи символов рисуем средствами GDI (поддерживают кириллицу)
            using (Bitmap bmp = result.ToBitmap())
            {
                using (Graphics g = Graphics.FromImage(bmp))
                using (Font font = new Font("Arial", 14, FontStyle.Bold))
                {
                    foreach (FoundTemplateDesc f in processor.FoundTemplates)
                        g.DrawString(f.Char.ToString(), font, Brushes.Blue,
                                     f.Sample.Rect.Left, Math.Max(0, f.Sample.Rect.Top - 24));
                }
                result.Dispose();
                result = new Image<Bgr, byte>(bmp);
            }

            ShowInImageBox(result);
            textBoxResult.Text = processor.Text;

            // Диагностика: для каждого контура — 3 лучших шаблона
            if (checkBoxContours.Checked && !cameraRunning)
            {
                System.Text.StringBuilder sb = new System.Text.StringBuilder(processor.Text);
                sb.AppendLine().AppendLine().AppendLine("Лучшие шаблоны (x, y: символ сходство):");
                foreach (Sample s in processor.Samples)
                    sb.AppendLine(s.Rect.X + ", " + s.Rect.Y + ": " +
                                  processor.Finder.TopCandidates(processor.Templates, s, 3));
                textBoxResult.Text = sb.ToString();
            }
            labelInfo.Text = "Время: " + watch.ElapsedMilliseconds + " мс\n" +
                             "Контуров: " + processor.Samples.Count + "\n" +
                             "Распознано символов: " + processor.FoundTemplates.Count;
        }

        // Показывает изображение в imageBox1, уменьшив его под размер окна
        private void ShowInImageBox(Image<Bgr, byte> image)
        {
            double scale = Math.Min((double)(imageBox1.ClientSize.Width - 4) / image.Width,
                                    (double)(imageBox1.ClientSize.Height - 4) / image.Height);

            Image<Bgr, byte> toShow = image;
            if (scale < 1.0)
            {
                toShow = image.Resize(scale, INTER.CV_INTER_AREA);
                image.Dispose();
            }

            imageBox1.Image = toShow;

            if (shownImage != null && shownImage != toShow)
                shownImage.Dispose();
            shownImage = toShow;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopCamera();
        }
    }
}