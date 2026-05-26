namespace Lab1_Graphic
{
    public partial class Form1 : Form
    {
        GeometricObject myFigure = new GeometricObject();
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            double a = Convert.ToDouble(textBox1.Text);
            double b = Convert.ToDouble(textBox2.Text);
            double h = Convert.ToDouble(textBox3.Text);

            int width = pictureBox1.Width;
            int height = pictureBox1.Height;
            Bitmap bmp = new Bitmap(width, height);
            Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            g.Clear(Color.White);

            double yMin = double.MaxValue;
            double yMax = double.MinValue;

            for (double x = a; x <= b; x += h)
            {
                double y = Math.Sin(x);

                if (y < yMin) yMin = y;
                if (y > yMax) yMax = y;
            }

            if (yMin == yMax) { yMax += 1; yMin -= 1; }

            double Mx = width / (b - a);
            double My = height / (yMax - yMin);

            Pen axisPen = new Pen(Color.Black, 1);

            float xAxisY = (float)(height - (0 - yMin) * My);
            g.DrawLine(axisPen, 0, xAxisY, width, xAxisY);

            float yAxisX = (float)((0 - a) * Mx);
            g.DrawLine(axisPen, yAxisX, 0, yAxisX, height);

            Pen graphPen = new Pen(Color.Red, 2);
            PointF? prevPoint = null;

            for (double x = a; x <= b; x += h)
            {
                double y = Math.Sin(x);

                float xScr = (float)((x - a) * Mx);
                float yScr = (float)(height - (y - yMin) * My);

                PointF currPoint = new PointF(xScr, yScr);

                if (prevPoint != null)
                {
                    g.DrawLine(graphPen, prevPoint.Value, currPoint);
                }
                prevPoint = currPoint;

            }

            pictureBox1.Image = bmp;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = @"C:\Users\l\Documents\чну\VISUAL STUDIO\Lab1_Graphic\Lab1_Graphic\bin\Debug\net8.0-windows\figure.txt";
                myFigure.LoadFromFile(filePath);
                RedrawFigure();

                Bitmap bmp = new Bitmap(pictureBox1.Width, pictureBox1.Height);
                Graphics g = Graphics.FromImage(bmp);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.White);

                myFigure.Draw(g, pictureBox1.Width, pictureBox1.Height, Color.Green);
                pictureBox1.Image = bmp;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Сталася помилка: " + ex.Message, "Увага", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            myFigure.Translate(20, 0);
            RedrawFigure();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            myFigure.Scale(1.2f, 1.2f);
            RedrawFigure();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            myFigure.Rotate(15);
            RedrawFigure();
        }
        private void RedrawFigure()
        {
            Bitmap bmp = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            g.DrawLine(Pens.Black, 0, pictureBox1.Height / 2, pictureBox1.Width, pictureBox1.Height / 2);
            g.DrawLine(Pens.Black, pictureBox1.Width / 2, 0, pictureBox1.Width / 2, pictureBox1.Height);

            myFigure.Draw(g, pictureBox1.Width, pictureBox1.Height, Color.Green);
            pictureBox1.Image = bmp;
        }
    }
}

