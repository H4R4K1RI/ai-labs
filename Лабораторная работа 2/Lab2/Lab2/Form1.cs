using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Features2D;
using Emgu.CV.Structure;
using Emgu.CV.Util;

namespace Lab2
{
    public partial class Form1 : Form
    {
        // Параметры поиска
        private const double HessianThreshold = 500;     // порог гессиана: чем больше, тем меньше (но надёжнее) точек
        private const int K = 2;                         // число ближайших соседей при сопоставлении
        private const double UniquenessThreshold = 0.8;  // тест отношения расстояний (тест Лоу)
        private const int MinMatches = 10;               // минимум совпадений, чтобы считать объект найденным
        private const int MaxModelSize = 400;            // образец уменьшается до этого размера (пикс.)
        private const int MaxSceneSize = 1024;           // большие фото сцены уменьшаются до этого размера

        private SURFDetector surf = new SURFDetector(HessianThreshold, false);

        // Данные образца (считаются один раз при загрузке)
        private Image<Gray, byte> modelImage;
        private VectorOfKeyPoint modelKeyPoints;
        private Matrix<float> modelDescriptors;
        private BruteForceMatcher<float> matcher;

        // Камера
        private Capture capture;
        private bool cameraRunning = false;
        private Image<Bgr, byte> shownImage;

        public Form1()
        {
            InitializeComponent();
        }

        // ---------------------------------------------------------------
        // Загрузка изображения-образца и вычисление его признаков
        // ---------------------------------------------------------------
        private void btnLoadModel_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp|Все файлы|*.*";
            if (dlg.ShowDialog() != DialogResult.OK)
                return;

            Image<Gray, byte> img = new Image<Gray, byte>(dlg.FileName);

            // Большой образец уменьшаем: так быстрее и результат помещается на экран
            if (Math.Max(img.Width, img.Height) > MaxModelSize)
            {
                double s = (double)MaxModelSize / Math.Max(img.Width, img.Height);
                Image<Gray, byte> small = img.Resize(s, INTER.CV_INTER_AREA);
                img.Dispose();
                img = small;
            }

            // Ключевые точки и дескрипторы образца
            VectorOfKeyPoint kp = surf.DetectKeyPointsRaw(img, null);
            Matrix<float> desc = surf.ComputeDescriptorsRaw(img, null, kp);

            if (desc == null || desc.Rows < K)
            {
                MessageBox.Show("На образце найдено слишком мало ключевых точек.\n" +
                                "Выберите более контрастное изображение с деталями.",
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Освобождаем данные предыдущего образца
            if (matcher != null) matcher.Dispose();
            if (modelDescriptors != null) modelDescriptors.Dispose();
            if (modelKeyPoints != null) modelKeyPoints.Dispose();
            if (modelImage != null) modelImage.Dispose();

            modelImage = img;
            modelKeyPoints = kp;
            modelDescriptors = desc;

            // Сопоставитель полным перебором, евклидово расстояние
            matcher = new BruteForceMatcher<float>(DistanceType.L2);
            matcher.Add(modelDescriptors);

            SetModelPreview(new Bitmap(dlg.FileName));
            labelModelInfo.Text = "Ключевых точек в образце: " + modelKeyPoints.Size;
        }

        // ---------------------------------------------------------------
        // Режим 1: поиск объекта на статичном изображении
        // ---------------------------------------------------------------
        private void btnLoadScene_Click(object sender, EventArgs e)
        {
            if (!CheckModel())
                return;

            StopCamera();

            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp|Все файлы|*.*";
            if (dlg.ShowDialog() != DialogResult.OK)
                return;

            Image<Bgr, byte> scene = new Image<Bgr, byte>(dlg.FileName);

            // Большие фотографии уменьшаем, чтобы поиск не длился секунду
            if (Math.Max(scene.Width, scene.Height) > MaxSceneSize)
            {
                double s = (double)MaxSceneSize / Math.Max(scene.Width, scene.Height);
                Image<Bgr, byte> small = scene.Resize(s, INTER.CV_INTER_AREA);
                scene.Dispose();
                scene = small;
            }

            using (scene)
            {
                string info;
                Image<Bgr, byte> result = FindObject(scene, out info);
                ShowInImageBox(result);
                labelInfo.Text = info;
            }
        }

        // ---------------------------------------------------------------
        // Режим 2: поиск объекта в реальном времени по видео с камеры
        // ---------------------------------------------------------------
        private void btnCamera_Click(object sender, EventArgs e)
        {
            if (cameraRunning)
            {
                StopCamera();
                return;
            }

            if (!CheckModel())
                return;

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
            if (frame == null)
                return;

            string info;
            Image<Bgr, byte> result = FindObject(frame, out info);
            ShowInImageBox(result);
            labelInfo.Text = info;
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
        // Поиск образца на сцене алгоритмом SURF.
        // Возвращает изображение: сцена + образец, линии между
        // совпавшими точками и красная рамка вокруг найденного объекта.
        // ---------------------------------------------------------------
        private Image<Bgr, byte> FindObject(Image<Bgr, byte> scene, out string info)
        {
            Stopwatch watch = Stopwatch.StartNew();

            using (Image<Gray, byte> observed = scene.Convert<Gray, byte>())
            using (VectorOfKeyPoint observedKeyPoints = surf.DetectKeyPointsRaw(observed, null))
            {
                Matrix<float> observedDescriptors = surf.ComputeDescriptorsRaw(observed, null, observedKeyPoints);

                // На сцене нет ключевых точек — сравнивать нечего
                if (observedDescriptors == null || observedDescriptors.Rows == 0)
                {
                    info = "На сцене не найдено ключевых точек";
                    return scene.Copy();
                }

                Matrix<int> indices = new Matrix<int>(observedDescriptors.Rows, K);
                Matrix<byte> mask = new Matrix<byte>(observedDescriptors.Rows, 1);
                HomographyMatrix homography = null;
                int matches;

                // 1. Для каждой точки сцены ищем 2 ближайшие точки образца
                using (Matrix<float> dist = new Matrix<float>(observedDescriptors.Rows, K))
                {
                    matcher.KnnMatch(observedDescriptors, indices, dist, K, null);

                    // 2. Оставляем только однозначные совпадения:
                    //    лучший сосед должен быть заметно ближе второго
                    mask.SetValue(255);
                    Features2DToolbox.VoteForUniqueness(dist, UniquenessThreshold, mask);
                }

                matches = CvInvoke.cvCountNonZero(mask);
                if (matches >= 4)
                {
                    // 3. Отсеиваем совпадения с несогласованным масштабом и поворотом
                    matches = Features2DToolbox.VoteForSizeAndOrientation(
                        modelKeyPoints, observedKeyPoints, indices, mask, 1.5, 20);

                    // 4. По оставшимся парам строим гомографию (RANSAC)
                    if (matches >= MinMatches)
                        homography = Features2DToolbox.GetHomographyMatrixFromMatchedFeatures(
                            modelKeyPoints, observedKeyPoints, indices, mask, 2);
                }

                // 5. Рисуем ключевые точки и линии между совпадениями
                Features2DToolbox.KeypointDrawType drawType = checkBoxKeypoints.Checked
                    ? Features2DToolbox.KeypointDrawType.DEFAULT
                    : Features2DToolbox.KeypointDrawType.NOT_DRAW_SINGLE_POINTS;

                Image<Bgr, byte> result = Features2DToolbox.DrawMatches(
                    modelImage, modelKeyPoints, observed, observedKeyPoints,
                    indices, new Bgr(0, 255, 0), new Bgr(255, 0, 0), mask, drawType);

                // 6. Проецируем углы образца на сцену и обводим найденный объект,
                //    если рамка получилась правдоподобной
                bool found = false;
                if (homography != null)
                {
                    Rectangle rect = modelImage.ROI;
                    PointF[] pts = new PointF[]
                    {
                        new PointF(rect.Left,  rect.Bottom),
                        new PointF(rect.Right, rect.Bottom),
                        new PointF(rect.Right, rect.Top),
                        new PointF(rect.Left,  rect.Top)
                    };
                    homography.ProjectPoints(pts);
                    homography.Dispose();

                    found = IsValidQuad(pts, observed.Width * observed.Height);
                    if (found)
                        result.DrawPolyline(Array.ConvertAll<PointF, Point>(pts, Point.Round),
                                            true, new Bgr(Color.Red), 4);
                }

                watch.Stop();
                info = "Время обработки: " + watch.ElapsedMilliseconds + " мс\n" +
                       "Точек на сцене: " + observedKeyPoints.Size + "\n" +
                       "Совпадений: " + matches + "\n" +
                       "Объект " + (found ? "НАЙДЕН" : "не найден");

                observedDescriptors.Dispose();
                indices.Dispose();
                mask.Dispose();
                return result;
            }
        }

        // ---------------------------------------------------------------
        // Проверка, что найденная рамка похожа на реальный объект:
        // четырёхугольник выпуклый, а его площадь не слишком мала и
        // не больше самой сцены. Отсекает «вывернутые» рамки, которые
        // получаются из ошибочных совпадений.
        // ---------------------------------------------------------------
        private static bool IsValidQuad(PointF[] p, double sceneArea)
        {
            int sign = 0;
            for (int i = 0; i < 4; i++)
            {
                PointF a = p[i], b = p[(i + 1) % 4], c = p[(i + 2) % 4];
                double cross = (b.X - a.X) * (c.Y - b.Y) - (b.Y - a.Y) * (c.X - b.X);
                int s = Math.Sign(cross);
                if (s == 0) return false;
                if (sign == 0) sign = s;
                else if (s != sign) return false;   // не выпуклый
            }

            // Площадь по формуле Гаусса (шнурования)
            double area = 0;
            for (int i = 0; i < 4; i++)
            {
                PointF a = p[i], b = p[(i + 1) % 4];
                area += a.X * b.Y - b.X * a.Y;
            }
            area = Math.Abs(area) / 2;

            return area > sceneArea * 0.005 && area < sceneArea;
        }

        // ---------------------------------------------------------------
        // Вспомогательные методы
        // ---------------------------------------------------------------
        private bool CheckModel()
        {
            if (modelImage == null)
            {
                MessageBox.Show("Сначала загрузите изображение-образец объекта.",
                                "Нет образца", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            return true;
        }

        // Показывает изображение в imageBox1, уменьшив его под размер окна
        private void ShowInImageBox(Image<Bgr, byte> image)
        {
            // ClientSize без рамки и с небольшим запасом — иначе появляются полосы прокрутки
            double scale = Math.Min((double)(imageBox1.ClientSize.Width - 4) / image.Width,
                                    (double)(imageBox1.ClientSize.Height - 4) / image.Height);

            Image<Bgr, byte> toShow = image;
            if (scale < 1.0)
            {
                toShow = image.Resize(scale, INTER.CV_INTER_LINEAR);
                image.Dispose();
            }

            imageBox1.Image = toShow;

            if (shownImage != null && shownImage != toShow)
                shownImage.Dispose();
            shownImage = toShow;
        }

        private void SetModelPreview(Image img)
        {
            Image old = pictureBoxModel.Image;
            pictureBoxModel.Image = img;
            if (old != null)
                old.Dispose();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopCamera();
        }
    }
}
