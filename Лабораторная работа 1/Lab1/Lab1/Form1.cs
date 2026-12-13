using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Emgu.CV.Cvb;
using Emgu.CV.UI;

namespace Lab1
{
    public partial class Form1 : Form
    {
        // Папка, куда установлен Emgu CV (там лежат xml-файлы каскадов Хаара)
        private const string CascadeDir = @"C:\Emgu\emgucv-windows-x86 2.4.0.1717\bin";

        private HaarCascade faceCascade;    // каскад для поиска лиц
        private HaarCascade eyeCascade;     // каскад для поиска глаз

        private Capture capture;            // захват видео с веб-камеры
        private bool cameraRunning = false;
        private Image<Bgr, byte> shownImage; // кадр, который сейчас показан в imageBox1

        public Form1()
        {
            InitializeComponent();

            try
            {
                faceCascade = new HaarCascade(Path.Combine(CascadeDir, "haarcascade_frontalface_default.xml"));
                eyeCascade = new HaarCascade(Path.Combine(CascadeDir, "haarcascade_eye.xml"));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить xml-файлы каскадов Хаара.\n" +
                                "Проверьте путь CascadeDir в Form1.cs.\n\n" + ex.Message,
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------------------------------------------------------
        // Часть 1 (из методички): поиск лиц и глаз на изображении из файла
        // ---------------------------------------------------------------
        private void button1_Click(object sender, EventArgs e)
        {
            StopCamera();

            OpenFileDialog ok = new OpenFileDialog();
            ok.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp|Все файлы|*.*";
            if (ok.ShowDialog() != DialogResult.OK)
                return;

            SetPictureBoxImage(Image.FromFile(ok.FileName));

            Image<Bgr, byte> image = new Image<Bgr, byte>(ok.FileName);
            int faces = DetectFacesAndEyes(image);
            ShowInImageBox(image);
            this.Text = "Приложение EmguCV — найдено лиц: " + faces;
        }

        // ---------------------------------------------------------------
        // Часть 2 (задание): поиск лиц и глаз на видео с веб-камеры
        // ---------------------------------------------------------------
        private void button2_Click(object sender, EventArgs e)
        {
            if (cameraRunning)
            {
                StopCamera();
                return;
            }

            try
            {
                capture = new Capture();          // камера по умолчанию (индекс 0)
                capture.FlipHorizontal = true;    // зеркальное отображение, как в обычном "селфи"
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось подключиться к веб-камере.\n\n" + ex.Message,
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                capture = null;
                return;
            }

            // Кадры обрабатываются, когда приложение свободно от других событий
            Application.Idle += ProcessFrame;
            cameraRunning = true;
            button2.Text = "Остановить камеру";
        }

        // Обработка одного кадра с камеры
        private void ProcessFrame(object sender, EventArgs e)
        {
            if (capture == null)
                return;

            Image<Bgr, byte> frame = capture.QueryFrame();
            if (frame == null)
                return;

            // Слева — исходный кадр
            SetPictureBoxImage(frame.ToBitmap());

            // Справа — копия кадра с найденными лицами и глазами
            Image<Bgr, byte> result = frame.Copy();
            int faces = DetectFacesAndEyes(result);
            ShowInImageBox(result);

            this.Text = "Приложение EmguCV — камера, найдено лиц: " + faces;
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
            button2.Text = "Запустить камеру";
        }

        // ---------------------------------------------------------------
        // Поиск лиц и глаз. Рисует прямоугольники прямо на image.
        // Возвращает количество найденных лиц.
        // ---------------------------------------------------------------
        private int DetectFacesAndEyes(Image<Bgr, byte> image)
        {
            if (faceCascade == null || eyeCascade == null)
                return 0;

            using (Image<Gray, byte> grayImage = image.Convert<Gray, byte>())
            {
                // Выравнивание гистограммы — улучшает распознавание при плохом освещении
                grayImage._EqualizeHist();

                MCvAvgComp[] faces = grayImage.DetectHaarCascade(
                    faceCascade,
                    1.1,                                    // шаг масштабирования окна поиска
                    5,                                      // мин. число соседей (отсев ложных срабатываний)
                    HAAR_DETECTION_TYPE.DO_CANNY_PRUNING,
                    new Size(40, 40))[0];                   // минимальный размер лица

                foreach (MCvAvgComp face in faces)
                {
                    // Лицо — белый прямоугольник
                    image.Draw(face.rect, new Bgr(255, 255, 255), 3);

                    // Глаза ищем только в верхней части найденного лица:
                    // так быстрее и меньше ложных срабатываний (ноздри, рот и т.п.)
                    Rectangle upperFace = new Rectangle(
                        face.rect.X,
                        face.rect.Y,
                        face.rect.Width,
                        face.rect.Height * 6 / 10);

                    grayImage.ROI = upperFace;
                    MCvAvgComp[] eyes = grayImage.DetectHaarCascade(
                        eyeCascade,
                        1.1,
                        5,
                        HAAR_DETECTION_TYPE.DO_CANNY_PRUNING,
                        new Size(15, 15))[0];
                    grayImage.ROI = Rectangle.Empty;

                    foreach (MCvAvgComp eye in eyes)
                    {
                        // Координаты глаза получены относительно ROI — переводим в координаты кадра
                        Rectangle eyeRect = eye.rect;
                        eyeRect.Offset(upperFace.X, upperFace.Y);

                        // Глаз — красный прямоугольник
                        image.Draw(eyeRect, new Bgr(0, 0, 255), 2);
                    }
                }

                return faces.Length;
            }
        }

        // ---------------------------------------------------------------
        // Вспомогательные методы вывода
        // ---------------------------------------------------------------

        // Показывает изображение в imageBox1, уменьшив его под размер окна
        private void ShowInImageBox(Image<Bgr, byte> image)
        {
            double scale = Math.Min((double)imageBox1.Width / image.Width,
                                    (double)imageBox1.Height / image.Height);

            Image<Bgr, byte> toShow = image;
            if (scale < 1.0)
            {
                toShow = image.Resize(scale, INTER.CV_INTER_LINEAR);
                image.Dispose();
            }

            imageBox1.Image = toShow;

            // Освобождаем предыдущий кадр, чтобы не было утечки памяти
            if (shownImage != null && shownImage != toShow)
                shownImage.Dispose();
            shownImage = toShow;
        }

        private void SetPictureBoxImage(Image img)
        {
            Image old = pictureBox1.Image;
            pictureBox1.Image = img;
            if (old != null)
                old.Dispose();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopCamera();
        }
    }
}
