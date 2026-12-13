using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;

// =====================================================================
// Библиотека контурного анализа (по методическим рекомендациям, ЛР №3).
// Классы: Complex, Contour, Template, FoundTemplateDesc, TemplateFinder,
//         ImageProcessor, TemplateGenerator.
// =====================================================================
namespace Lab3
{
    // -----------------------------------------------------------------
    // Комплексное число a + ib — элементарный вектор контура
    // -----------------------------------------------------------------
    public struct Complex
    {
        public double Re, Im;

        public Complex(double re, double im) { Re = re; Im = im; }

        public double Abs { get { return Math.Sqrt(Re * Re + Im * Im); } }
        public double NormSq { get { return Re * Re + Im * Im; } }
        public double AngleDeg { get { return Math.Atan2(Im, Re) * 180.0 / Math.PI; } }

        public static Complex operator +(Complex a, Complex b) { return new Complex(a.Re + b.Re, a.Im + b.Im); }

        // Скалярное произведение комплексных чисел: (a+ib, c+id) = (a+ib)(c-id)
        public static Complex Dot(Complex a, Complex b)
        {
            return new Complex(a.Re * b.Re + a.Im * b.Im, a.Im * b.Re - a.Re * b.Im);
        }
    }

    // -----------------------------------------------------------------
    // Вектор-контур: последовательность элементарных векторов (EV)
    // -----------------------------------------------------------------
    public class Contour
    {
        public Complex[] EV;                       // элементарные векторы
        public int Length { get { return EV.Length; } }

        private Contour(Complex[] ev) { EV = ev; }

        // Создание вектор-контура длины k из точек контура с уравниванием:
        // контур равномерно передискретизируется по периметру в k точек
        // (лишние точки выбрасываются, недостающие — интерполируются)
        public static Contour FromPoints(Point[] pts, int k)
        {
            int n = pts.Length;
            double[] cum = new double[n + 1];
            for (int i = 0; i < n; i++)
            {
                Point a = pts[i], b = pts[(i + 1) % n];
                cum[i + 1] = cum[i] + Math.Sqrt((b.X - a.X) * (b.X - a.X) + (b.Y - a.Y) * (b.Y - a.Y));
            }
            double perimeter = cum[n];

            PointF[] res = new PointF[k];
            int j = 0;
            for (int i = 0; i < k; i++)
            {
                double t = i * perimeter / k;
                while (j < n - 1 && cum[j + 1] < t) j++;
                double seg = cum[j + 1] - cum[j];
                double a = seg > 0 ? (t - cum[j]) / seg : 0;
                Point p = pts[j], q = pts[(j + 1) % n];
                res[i] = new PointF((float)(p.X + a * (q.X - p.X)), (float)(p.Y + a * (q.Y - p.Y)));
            }

            // Элементарные векторы — разности соседних точек
            Complex[] ev = new Complex[k];
            for (int i = 0; i < k; i++)
            {
                PointF p = res[i], q = res[(i + 1) % k];
                ev[i] = new Complex(q.X - p.X, q.Y - p.Y);
            }
            return new Contour(ev);
        }

        // Норма вектор-контура |Г| = sqrt(sum |ev_i|^2)
        public double Norm()
        {
            double s = 0;
            foreach (Complex c in EV) s += c.NormSq;
            return Math.Sqrt(s);
        }

        // Скалярное произведение (Г, K(m)), где K(m) — контур K,
        // циклически сдвинутый на m элементарных векторов
        public Complex Dot(Contour k, int shift)
        {
            Complex sum = new Complex(0, 0);
            int n = Length;
            for (int i = 0; i < n; i++)
                sum = sum + Complex.Dot(EV[i], k.EV[(i + shift) % n]);
            return sum;
        }

        // Интеркорреляционная функция (ICF): максимум нормированного
        // скалярного произведения по всем сдвигам начальной точки.
        // Учитываются только сдвиги, при которых угол поворота не больше
        // maxAngle: у симметричных букв (N, S, Z, H, O) максимум может
        // прийтись на поворот 180°, и его нельзя просто отбросить.
        // Возвращает меру сходства [0..1] и угол поворота (градусы).
        public double MaxInterCorrelation(Contour k, double maxAngle, out double angle)
        {
            double norms = Norm() * k.Norm();
            double best = 0;
            angle = 0;
            if (norms == 0) return 0;

            for (int m = 0; m < Length; m++)
            {
                Complex t = Dot(k, m);
                if (Math.Abs(t.AngleDeg) > maxAngle) continue;
                double r = t.Abs / norms;
                if (r > best)
                {
                    best = r;
                    angle = t.AngleDeg;
                }
            }
            return best;
        }

        // Автокорреляционная функция (ACF): v(m) = (Г, Г(m)) / |Г|^2.
        // Не зависит от выбора начальной точки и симметрична, поэтому
        // хранится только первая половина модулей — дескриптор ACF.
        public double[] AcfDescriptor()
        {
            double n2 = Norm();
            n2 *= n2;
            int half = Length / 2;
            double[] d = new double[half];
            for (int m = 1; m <= half; m++)
                d[m - 1] = n2 > 0 ? Dot(this, m).Abs / n2 : 0;
            return d;
        }

        public static double DescriptorDistance(double[] a, double[] b)
        {
            double s = 0;
            for (int i = 0; i < a.Length; i++) s += (a[i] - b[i]) * (a[i] - b[i]);
            return Math.Sqrt(s);
        }
    }

    // -----------------------------------------------------------------
    // Шаблон: символ, его вектор-контур и дескриптор ACF
    // -----------------------------------------------------------------
    public class Template
    {
        public char Name;
        public Contour Contour;
        public double[] Acf;

        public Template(char name, Contour contour)
        {
            Name = name;
            Contour = contour;
            Acf = contour.AcfDescriptor();
        }
    }

    // -----------------------------------------------------------------
    // Контур, найденный на изображении
    // -----------------------------------------------------------------
    public class Sample
    {
        public Point[] Points;
        public Rectangle Rect;
        public Contour Contour;
        public double[] Acf;
    }

    // -----------------------------------------------------------------
    // Результат распознавания одного контура
    // -----------------------------------------------------------------
    public class FoundTemplateDesc
    {
        public Sample Sample;
        public Template Template;
        public double Rate;    // коэффициент сходства (максимум ICF)
        public double Angle;   // угол поворота относительно шаблона
        public char Char;      // итоговый символ (после уточнения регистра)
    }

    // -----------------------------------------------------------------
    // Поиск наиболее похожего шаблона для контура
    // -----------------------------------------------------------------
    public class TemplateFinder
    {
        public double MinICF = 0.75;              // минимальное сходство
        public double MaxAngle = 45;              // допустимый поворот (иначе путаются n/u, 6/9)
        public double MaxAcfDistance = double.MaxValue; // предварительный отсев по ACF (выкл.)

        // Диагностика: n лучших шаблонов для контура (символ и сходство)
        public string TopCandidates(List<Template> templates, Sample sample, int n)
        {
            return string.Join(", ", templates
                .Select(t => { double a; return new { t.Name, Rate = sample.Contour.MaxInterCorrelation(t.Contour, MaxAngle, out a) }; })
                .OrderByDescending(x => x.Rate).Take(n)
                .Select(x => x.Name + " " + x.Rate.ToString("0.00")));
        }

        public FoundTemplateDesc FindTemplate(List<Template> templates, Sample sample)
        {
            FoundTemplateDesc best = null;
            foreach (Template t in templates)
            {
                // Быстрый предварительный отсев по дескрипторам ACF
                if (Contour.DescriptorDistance(sample.Acf, t.Acf) > MaxAcfDistance)
                    continue;

                double angle;
                double rate = sample.Contour.MaxInterCorrelation(t.Contour, MaxAngle, out angle);

                if (rate >= MinICF && (best == null || rate > best.Rate))
                    best = new FoundTemplateDesc { Sample = sample, Template = t, Rate = rate, Angle = angle, Char = t.Name };
            }
            return best;
        }
    }

    // -----------------------------------------------------------------
    // Обработка изображения: бинаризация, контуры, фильтрация,
    // уравнивание, распознавание и сборка текста
    // -----------------------------------------------------------------
    public class ImageProcessor
    {
        public int EqualizeLength = 30;     // длина вектор-контура k
        public int AdaptiveBlockSize = 31;  // окно адаптивной бинаризации (нечётное)
        public double AdaptiveParam = 10;   // константа адаптивной бинаризации
        public double MinArea = 40;         // фильтрация мелкого шума
        public int MinHeight = 8;
        public int MinPoints = 20;

        public List<Template> Templates = new List<Template>();
        public TemplateFinder Finder = new TemplateFinder();

        public List<Sample> Samples = new List<Sample>();
        public List<FoundTemplateDesc> FoundTemplates = new List<FoundTemplateDesc>();
        public string Text = "";

        // Мелкие пятна (точки над i, j) — для уточнения символов
        private List<Rectangle> dots = new List<Rectangle>();

        public void ProcessImage(Image<Bgr, byte> image)
        {
            Samples.Clear();
            FoundTemplates.Clear();
            dots.Clear();

            // 1. Перевод в оттенки серого (сглаживание не используется:
            //    на тонких буквах оно склеивает и стирает контуры)
            using (Image<Gray, byte> gray = image.Convert<Gray, byte>())
            // 2. Адаптивная бинаризация (тёмный текст становится белым)
            using (Image<Gray, byte> bw = gray.ThresholdAdaptive(new Gray(255),
                       ADAPTIVE_THRESHOLD_TYPE.CV_ADAPTIVE_THRESH_MEAN_C,
                       THRESH.CV_THRESH_BINARY_INV, AdaptiveBlockSize, new Gray(AdaptiveParam)))
            {
                // 3. Извлечение внешних контуров, 4. фильтрация по линейным параметрам
                foreach (Point[] pts in ExtractContours(bw, MinArea, MinHeight, MinPoints))
                {
                    // 5. Уравнивание контура и вычисление дескриптора ACF
                    Sample s = new Sample();
                    s.Points = pts;
                    s.Rect = BoundingRect(pts);
                    s.Contour = Contour.FromPoints(pts, EqualizeLength);
                    s.Acf = s.Contour.AcfDescriptor();
                    Samples.Add(s);

                    // 6. Поиск максимально подходящего шаблона
                    FoundTemplateDesc found = Finder.FindTemplate(Templates, s);
                    if (found != null)
                        FoundTemplates.Add(found);
                }

                // Мелкие контуры, которые отсеяли фильтром, — кандидаты в точки
                foreach (Point[] pts in ExtractContours(bw, 3, 2, 4))
                {
                    Rectangle r = BoundingRect(pts);
                    if (r.Height < MinHeight && r.Width < MinHeight * 2)
                        dots.Add(r);
                }
            }

            // Контуры намного ниже типичного символа (точки над i, запятые,
            // шум) не считаются буквами, но запоминаются как точки
            if (Samples.Count > 0)
            {
                double medianH = Median(Samples.Select(s => (double)s.Rect.Height));
                foreach (FoundTemplateDesc f in FoundTemplates.Where(x => x.Sample.Rect.Height < 0.45 * medianH).ToList())
                {
                    dots.Add(f.Sample.Rect);
                    FoundTemplates.Remove(f);
                }
            }

            Text = BuildText(FoundTemplates, dots);
        }

        public static List<Point[]> ExtractContours(Image<Gray, byte> bw, double minArea, int minHeight, int minPoints)
        {
            List<Point[]> result = new List<Point[]>();
            using (MemStorage storage = new MemStorage())
            {
                for (Contour<Point> c = bw.FindContours(CHAIN_APPROX_METHOD.CV_CHAIN_APPROX_NONE,
                                                         RETR_TYPE.CV_RETR_EXTERNAL, storage);
                     c != null; c = c.HNext)
                {
                    if (c.Total < minPoints) continue;
                    if (c.Area < minArea) continue;
                    if (c.BoundingRectangle.Height < minHeight) continue;
                    result.Add(c.ToArray());
                }
            }
            return result;
        }

        private static Rectangle BoundingRect(Point[] pts)
        {
            int x0 = pts.Min(p => p.X), y0 = pts.Min(p => p.Y);
            int x1 = pts.Max(p => p.X), y1 = pts.Max(p => p.Y);
            return new Rectangle(x0, y0, x1 - x0 + 1, y1 - y0 + 1);
        }

        // Сборка текста: символы группируются в строки по вертикали,
        // в строке сортируются слева направо, большие промежутки — пробелы.
        // Регистр «круглых» букв (c, o, s, u, v, w, x, z) контурный анализ
        // не различает (он инвариантен к масштабу), поэтому он уточняется
        // по высоте символа относительно высоты строки.
        private static string BuildText(List<FoundTemplateDesc> found, List<Rectangle> dots)
        {
            List<List<FoundTemplateDesc>> lines = new List<List<FoundTemplateDesc>>();
            foreach (FoundTemplateDesc f in found.OrderBy(x => x.Sample.Rect.Top))
            {
                Rectangle r = f.Sample.Rect;
                double cy = r.Top + r.Height / 2.0;
                List<FoundTemplateDesc> line = lines.FirstOrDefault(l =>
                {
                    Rectangle a = l[0].Sample.Rect;
                    return cy > a.Top && cy < a.Bottom;
                });
                if (line == null) { line = new List<FoundTemplateDesc>(); lines.Add(line); }
                line.Add(f);
            }

            const string caseAmbiguous = "cosuvwxz";            // одинаковы по форме в обоих регистрах
            const string xLetters = "aemnr";                   // строчные без заглавных двойников
            const string tall = "ABDEFGHKLMNRTY023456789bdfhk"; // высота заглавной буквы
            List<string> result = new List<string>();

            foreach (List<FoundTemplateDesc> line in lines)
            {
                List<FoundTemplateDesc> sorted = line.OrderBy(f => f.Sample.Rect.Left).ToList();

                // Опорные размеры строки: высота и верх строчных букв (x-height),
                // если их нет — высота заглавных
                double xHeight = Median(sorted.Where(f => xLetters.IndexOf(f.Template.Name) >= 0)
                                              .Select(f => (double)f.Sample.Rect.Height));
                double xTop = Median(sorted.Where(f => xLetters.IndexOf(f.Template.Name) >= 0)
                                           .Select(f => (double)f.Sample.Rect.Top));
                double capHeight = Median(sorted.Where(f => tall.IndexOf(f.Template.Name) >= 0)
                                                .Select(f => (double)f.Sample.Rect.Height));
                double medianHeight = Median(sorted.Select(f => (double)f.Sample.Rect.Height));

                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                for (int i = 0; i < sorted.Count; i++)
                {
                    FoundTemplateDesc f = sorted[i];
                    char ch = f.Template.Name;
                    Rectangle r = f.Sample.Rect;

                    // Регистр «круглых» букв — по высоте символа
                    if (caseAmbiguous.IndexOf(char.ToLower(ch)) >= 0)
                    {
                        if (xHeight > 0) ch = r.Height > 1.2 * xHeight ? char.ToUpper(ch) : char.ToLower(ch);
                        else if (capHeight > 0) ch = r.Height > 0.85 * capHeight ? char.ToUpper(ch) : char.ToLower(ch);
                    }

                    // P и p одной высоты, но верх у p на уровне строчных букв
                    if (xHeight > 0 && (ch == 'P' || ch == 'p'))
                        ch = r.Top > xTop - 0.2 * xHeight ? 'p' : 'P';

                    // «Палочки» i, l, I по форме контура одинаковы:
                    //  - короткая или с точкой над ней — это i;
                    //  - рядом со строчными буквами — l;
                    //  - иначе — заглавная I
                    if (ch == 'l' || ch == 'I' || ch == 'i')
                    {
                        bool shortStem = xHeight > 0 && r.Height < 1.2 * xHeight;
                        bool hasDot = dots.Any(d =>
                            r.Top - d.Bottom >= -1 && r.Top - d.Bottom <= 0.6 * r.Height &&
                            d.Width >= 0.5 * r.Width && d.Width <= 2.5 * r.Width &&
                            d.Left + d.Width / 2 >= r.Left - 2 && d.Left + d.Width / 2 <= r.Right + 2);
                        bool prevLower = i > 0 && char.IsLower(sorted[i - 1].Char);
                        bool nextLower = xHeight > 0 && i + 1 < sorted.Count &&
                                         sorted[i + 1].Sample.Rect.Height < 1.2 * xHeight;

                        if (shortStem || hasDot) ch = 'i';
                        else if (prevLower || nextLower) ch = 'l';
                        else ch = 'I';
                    }

                    f.Char = ch;

                    if (i > 0 && f.Sample.Rect.Left - sorted[i - 1].Sample.Rect.Right > 0.3 * medianHeight)
                        sb.Append(' ');
                    sb.Append(ch);
                }
                result.Add(sb.ToString());
            }
            return string.Join(Environment.NewLine, result);
        }

        private static double Median(IEnumerable<double> values)
        {
            List<double> v = values.OrderBy(x => x).ToList();
            return v.Count > 0 ? v[v.Count / 2] : 0;
        }
    }

    // -----------------------------------------------------------------
    // Автоматическая генерация шаблонов букв и цифр по шрифту
    // -----------------------------------------------------------------
    public static class TemplateGenerator
    {
        // Если задано — изображения шаблонов сохраняются в эту папку (для отладки)
        public static string DebugDir = null;

        public static List<Template> Generate(string alphabet, FontFamily family, int equalizeLength)
        {
            List<Template> list = new List<Template>();
            foreach (FontStyle style in new[] { FontStyle.Regular, FontStyle.Bold })
            {
                if (!family.IsStyleAvailable(style)) continue;
                using (Font font = new Font(family, 64, style, GraphicsUnit.Pixel))
                {
                    foreach (char ch in alphabet.Distinct())
                    {
                        if (char.IsWhiteSpace(ch)) continue;
                        Point[] pts = RenderCharContour(ch, font, style);
                        if (pts != null)
                            list.Add(new Template(ch, Contour.FromPoints(pts, equalizeLength)));
                    }
                }
            }
            return list;
        }

        // Рисует символ чёрным на белом и возвращает его самый крупный
        // внешний контур (у «i», «j» это стебель без точки)
        private static Point[] RenderCharContour(char ch, Font font, FontStyle style)
        {
            using (Bitmap bmp = new Bitmap(140, 140))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.White);
                    // Без подгонки под пиксельную сетку: она искажает мелкие
                    // детали (например, флажок у цифры 1)
                    g.TextRenderingHint = TextRenderingHint.AntiAlias;
                    g.DrawString(ch.ToString(), font, Brushes.Black, 25, 15);
                }

                using (Image<Gray, byte> img = new Image<Gray, byte>(bmp))
                using (Image<Gray, byte> bw = img.ThresholdBinaryInv(new Gray(128), new Gray(255)))
                {
                    List<Point[]> contours = ImageProcessor.ExtractContours(bw, 10, 4, 10);
                    if (contours.Count == 0) return null;
                    Point[] best = contours.OrderByDescending(c => c.Length).First();

                    if (DebugDir != null)
                    {
                        // Имя файла по коду символа: в Windows A.png и a.png — один файл
                        using (Image<Bgr, byte> dbg = bw.Convert<Bgr, byte>())
                        {
                            dbg.DrawPolyline(best, true, new Bgr(0, 0, 255), 1);
                            dbg.Save(System.IO.Path.Combine(DebugDir,
                                string.Format("{0}_{1}_{2}.png", (int)ch, ch, style)));
                        }
                    }
                    return best;
                }
            }
        }
    }
}