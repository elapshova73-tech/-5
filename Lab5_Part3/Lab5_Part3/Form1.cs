using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Lab5_Part3
{
    public partial class Form1 : Form
    {
        // ===== Часть II: регулируемые параметры =====
        private Color penColor = Color.RoyalBlue;
        private Font textFont = new Font("Arial", 12, FontStyle.Italic);
        private Bitmap loadedBitmap = null;

        // ===== Часть III: фигура по щелчку и модифицированный битмап =====
        private Point pathPosition = new Point(-1, -1);
        private Bitmap modifiedBitmap = null;

        public Form1()
        {
            // Двойная буферизация формы (Часть III, п.2)
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();

            InitializeComponent();

            // --- Подключение событий вручную ---
            this.Paint += Form1_Paint;
            this.MouseClick += Form1_MouseClick;

            btnColor.Click += btnColor_Click;
            btnFont.Click += btnFont_Click;
            btnLoadImage.Click += btnLoadImage_Click;
            btnReset.Click += btnReset_Click;

            pictureBox1.Paint += pictureBox1_Paint;
            comboMode.SelectedIndexChanged += comboMode_SelectedIndexChanged;

            // Заполняем ComboBox из кода
            comboMode.Items.Add("Обычный");
            comboMode.Items.Add("С масштабированием");
            comboMode.Items.Add("Растянуть на PictureBox");
            comboMode.SelectedIndex = 0;

            // Двойная буферизация PictureBox
            pictureBox1.GetType()
                .GetProperty("DoubleBuffered",
                    System.Reflection.BindingFlags.Instance |
                    System.Reflection.BindingFlags.NonPublic)
                .SetValue(pictureBox1, true, null);
        }

        // Пустой метод на случай, если дизайнер ссылается на Form1_Load
        private void Form1_Load(object sender, EventArgs e)
        {
        }

        // ============================================================
        // ЧАСТЬ I (Вариант А) + ЧАСТЬ II (цвет/шрифт)
        // + ЧАСТЬ III (GraphicsPath по щелчку)
        // ============================================================
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // 1. Прямоугольник с DashStyle (Часть I)
            using (Pen penRect = new Pen(penColor, 3))
            {
                penRect.DashStyle = DashStyle.DashDot;
                g.DrawRectangle(penRect, 30, 30, 200, 100);
            }

            // 2. Замкнутая кривая с заливкой (Часть I)
            Point[] closedCurvePoints = {
                new Point(30, 180),
                new Point(120, 150),
                new Point(220, 190),
                new Point(180, 260),
                new Point(60, 250)
            };
            g.FillClosedCurve(Brushes.LightSkyBlue, closedCurvePoints);
            using (Pen penCurve = new Pen(penColor, 2))
            {
                g.DrawClosedCurve(penCurve, closedCurvePoints);
            }

            // 3. Кривая Безье (Часть I)
            using (Pen penBezier = new Pen(Color.DarkGreen, 3))
            {
                g.DrawBezier(penBezier,
                    new Point(300, 50),
                    new Point(450, 20),
                    new Point(500, 200),
                    new Point(350, 250));
            }

            // 4. Многострочная надпись (Часть I + II: шрифт из textFont)
            string multiText = "Вариант А\nМногострочная\nнадпись";
            g.DrawString(multiText, textFont, Brushes.Black, 30, 320);

            // 5. ЧАСТЬ III, п.1 — сложная фигура на основе GraphicsPath по щелчку мыши
            if (pathPosition.X >= 0)
            {
                using (GraphicsPath complexPath = CreateComplexPath(pathPosition))
                using (Pen pathPen = new Pen(Color.DarkRed, 3))
                using (SolidBrush pathBrush = new SolidBrush(Color.FromArgb(120, Color.Orange)))
                {
                    g.FillPath(pathBrush, complexPath);
                    g.DrawPath(pathPen, complexPath);
                }
            }
        }

        // ============================================================
        // ЧАСТЬ III — GraphicsPath и щелчок мыши
        // ============================================================
        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            pathPosition = e.Location;
            this.Invalidate();
        }

        private GraphicsPath CreateComplexPath(Point origin)
        {
            GraphicsPath path = new GraphicsPath();
            int x = origin.X;
            int y = origin.Y;

            // Звезда (полигон)
            Point[] starPoints = {
                new Point(x,      y - 60),
                new Point(x + 20, y - 20),
                new Point(x + 60, y - 20),
                new Point(x + 30, y + 10),
                new Point(x + 45, y + 50),
                new Point(x,      y + 25),
                new Point(x - 45, y + 50),
                new Point(x - 30, y + 10),
                new Point(x - 60, y - 20),
                new Point(x - 20, y - 20)
            };
            path.AddPolygon(starPoints);

            // Хвост — кривая Безье
            path.AddBezier(
                new Point(x + 10, y + 40),
                new Point(x + 40, y + 70),
                new Point(x + 20, y + 110),
                new Point(x + 60, y + 130));

            return path;
        }

        // Попиксельная модификация изображения (инверсия цветов)
        private void ApplyPixelModification(Bitmap source)
        {
            Bitmap result = new Bitmap(source.Width, source.Height);

            for (int y = 0; y < source.Height; y++)
            {
                for (int x = 0; x < source.Width; x++)
                {
                    Color c = source.GetPixel(x, y);
                    Color inv = Color.FromArgb(c.A, 255 - c.R, 255 - c.G, 255 - c.B);
                    result.SetPixel(x, y, inv);
                }
            }

            if (modifiedBitmap != null) modifiedBitmap.Dispose();
            modifiedBitmap = result;
        }

        // ============================================================
        // ЧАСТЬ II — обработчики кнопок и PictureBox
        // ============================================================
        private void btnColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog cd = new ColorDialog())
            {
                cd.Color = penColor;
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    penColor = cd.Color;
                    this.Invalidate();
                }
            }
        }

        private void btnFont_Click(object sender, EventArgs e)
        {
            using (FontDialog fd = new FontDialog())
            {
                fd.Font = textFont;
                if (fd.ShowDialog() == DialogResult.OK)
                {
                    textFont = fd.Font;
                    this.Invalidate();
                }
            }
        }

        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    if (loadedBitmap != null) loadedBitmap.Dispose();
                    loadedBitmap = new Bitmap(ofd.FileName);

                    // Часть III: попиксельная модификация
                    ApplyPixelModification(loadedBitmap);

                    pictureBox1.Invalidate();
                }
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            pathPosition = new Point(-1, -1);
            this.Invalidate();
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            Bitmap toDraw = modifiedBitmap ?? loadedBitmap;
            if (toDraw == null) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (comboMode.SelectedIndex == 0)
            {
                g.DrawImageUnscaled(toDraw, 10, 10);
            }
            else if (comboMode.SelectedIndex == 1)
            {
                g.DrawImage(toDraw, 10, 10,
                    toDraw.Width / 2, toDraw.Height / 2);
            }
            else
            {
                g.DrawImage(toDraw, 0, 0,
                    pictureBox1.Width, pictureBox1.Height);
            }
        }

        private void comboMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            pictureBox1.Invalidate();
        }
    }
}