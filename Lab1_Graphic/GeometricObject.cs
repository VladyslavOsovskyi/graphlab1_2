using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;

namespace Lab1_Graphic
{
    public class GeometricObject
    {
        public List<PointF> Points { get; private set; }

        public GeometricObject()
        {
            Points = new List<PointF>();
        }

        public void LoadFromFile(string filePath)
        {
            Points.Clear();
            if (!File.Exists(filePath)) throw new FileNotFoundException($"Файл {filePath} не знайдено!");

            string[] lines = File.ReadAllLines(filePath);
            foreach (string line in lines)
            {
                string[] parts = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 2)
                {
                    float x = Convert.ToSingle(parts[0], System.Globalization.CultureInfo.InvariantCulture);
                    float y = Convert.ToSingle(parts[1], System.Globalization.CultureInfo.InvariantCulture);
                    Points.Add(new PointF(x, y));
                }
            }
        }

        public void Draw(Graphics g, int screenWidth, int screenHeight, Color color)
        {
            if (Points.Count < 2) return;

            Pen pen = new Pen(color, 2);
            float centerX = screenWidth / 2f;
            float centerY = screenHeight / 2f;

            PointF[] screenPoints = new PointF[Points.Count];
            for (int i = 0; i < Points.Count; i++)
            {
                float xScr = centerX + Points[i].X;
                float yScr = centerY - Points[i].Y;
                screenPoints[i] = new PointF(xScr, yScr);
            }
            g.DrawPolygon(pen, screenPoints);
        }

        public void Destroy()
        {
            Points.Clear();
        }

        public void Translate(float dx, float dy)
        {
            for (int i = 0; i < Points.Count; i++)
            {
                float newX = Points[i].X + dx;
                float newY = Points[i].Y + dy;
                Points[i] = new PointF(newX, newY);
            }
        }

        public void Scale(float sx, float sy)
        {
            float cx = 0, cy = 0;
            foreach (var p in Points) { cx += p.X; cy += p.Y; }
            cx /= Points.Count;
            cy /= Points.Count;

            for (int i = 0; i < Points.Count; i++)
            {

                float newX = (Points[i].X - cx) * sx + cx;
                float newY = (Points[i].Y - cy) * sy + cy;
                Points[i] = new PointF(newX, newY);
            }
        }

        public void Rotate(float angleDegrees)
        {
            float angleRadians = (float)(angleDegrees * Math.PI / 180.0);
            float cosA = (float)Math.Cos(angleRadians);
            float sinA = (float)Math.Sin(angleRadians);

            float cx = 0, cy = 0;
            foreach (var p in Points) { cx += p.X; cy += p.Y; }
            cx /= Points.Count;
            cy /= Points.Count;

            for (int i = 0; i < Points.Count; i++)
            {
                float x = Points[i].X - cx;
                float y = Points[i].Y - cy;

                float newX = x * cosA - y * sinA + cx;
                float newY = x * sinA + y * cosA + cy;

                Points[i] = new PointF(newX, newY);
            }
        }
    }
}