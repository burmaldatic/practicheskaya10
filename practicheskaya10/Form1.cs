using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace practicheskaya10
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Paint += new PaintEventHandler(Form1_Paint);
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);

            Pen pen1 = new Pen(Color.Black, 1);
            Pen pen2 = new Pen(Color.Red, 4);
            Pen pen3 = new Pen(Color.Blue, 7);
            Pen penDash = new Pen(Color.Green, 2);
            penDash.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;

            g.DrawLine(pen1, 20, 20, 200, 20);

            g.DrawRectangle(pen2, 20, 40, 150, 80);

            g.DrawEllipse(pen3, 200, 40, 120, 80);

            Point[] points = {
                new Point(20, 200),
                new Point(100, 150),
                new Point(180, 200),
                new Point(260, 150)
            };

            g.DrawLines(penDash, points);

            SolidBrush brush = new SolidBrush(Color.Orange);
            g.FillRectangle(brush, 300, 40, 100, 100);

            SolidBrush brush2 = new SolidBrush(Color.LightBlue);
            g.FillEllipse(brush2, 300, 160, 100, 80);
        }
    }
}
    

