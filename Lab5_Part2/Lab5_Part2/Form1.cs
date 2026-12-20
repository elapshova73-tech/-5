using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Lab5_Part2
{
    public partial class Form1 : Form
    {
     
        private Color penColor = Color.RoyalBlue;
        private Font textFont = new Font("Arial", 12, FontStyle.Italic);
        private Bitmap loadedBitmap = null;

        public Form1()
        {
            InitializeComponent();

          
            this.Paint += Form1_Paint;
            btnColor.Click += btnColor_Click;
            btnFont.Click += btnFont_Click;
            btnLoadImage.Click += btnLoadImage_Click;
            pictureBox1.Paint += pictureBox1_Paint;
            comboMode.SelectedIndexChanged += comboMode_SelectedIndexChanged;

      
            comboMode.Items.Clear();
            comboMode.Items.Add("Обычный");
            comboMode.Items.Add("С масштабированием");
            comboMode.Items.Add("Растянуть на PictureBox");
            comboMode.SelectedIndex = 0;


            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
        }

        
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // 1. Прямоугольник с DashStyle
            using (Pen penRect = new Pen(penColor, 3))
            {
                penRect.DashStyle = DashStyle.DashDot;
                g.DrawRectangle(penRect, 30, 30, 200, 100);
            }

            // 2. Замкнутая кривая с заливкой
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

            // 3. Кривая Безье
            using (Pen penBezier = new Pen(Color.DarkGreen, 3))
            {
                g.DrawBezier(penBezier,
                    new Point(300, 50),
                    new Point(450, 20),
                    new Point(500, 200),
                    new Point(350, 250));
            }

            // 4. Многострочная надпись
            string multiText = "Вариант А\nМногострочная\nнадпись";
            g.DrawString(multiText, textFont, Brushes.Black, 30, 320);

            
        }



        // Кнопка «Цвет пера»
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

        // Кнопка «Шрифт»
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

        // Кнопка «Загрузить изображение»
        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    if (loadedBitmap != null) loadedBitmap.Dispose();
                    loadedBitmap = new Bitmap(ofd.FileName);
                    pictureBox1.Invalidate();
                }
            }
        }

        // Вывод изображения в PictureBox
        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            if (loadedBitmap == null) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (comboMode.SelectedIndex == 0)
            {
                // Обычный (исходный размер)
                g.DrawImageUnscaled(loadedBitmap, 10, 10);
            }
            else if (comboMode.SelectedIndex == 1)
            {
                // С масштабированием (в 2 раза меньше)
                g.DrawImage(loadedBitmap, 10, 10,
                    loadedBitmap.Width / 2, loadedBitmap.Height / 2);
            }
            else
            {
                // Растянуть на весь PictureBox
                g.DrawImage(loadedBitmap, 0, 0,
                    pictureBox1.Width, pictureBox1.Height);
            }
        }

        // Смена режима в ComboBox
        private void comboMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            pictureBox1.Invalidate();
        }
    }
}