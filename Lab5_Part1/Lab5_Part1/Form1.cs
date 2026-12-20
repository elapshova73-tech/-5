using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Lab5_Part1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Paint += Form1_Paint; 
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // 1. Прямоугольник с DashStyle
            using (Pen penRect = new Pen(Color.RoyalBlue, 3))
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
            using (Pen penCurve = new Pen(Color.DarkBlue, 2))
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
            using (Font font = new Font("Arial", 12, FontStyle.Italic))
            {
                string multiText = "Вариант А\nМногострочная\nнадпись";
                g.DrawString(multiText, font, Brushes.Black, 30, 320);
            }
        }
    }
}