using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static void Main()
    {
        const int width = 300;
        const int height = 200;
        const string outputPath = "output.jpg";

        // Create a new bitmap
        using (var bitmap = new Bitmap(width, height))
        {
            // Obtain a graphics surface for drawing
            using (var graphics = Graphics.FromImage(bitmap))
            {
                // Fill the background
                graphics.Clear(Color.LightGray);

                // Fill a rectangle with a solid brush
                using (var rectBrush = new SolidBrush(Color.CornflowerBlue))
                {
                    var rect = new Rectangle(20, 20, 120, 80);
                    graphics.FillRectangle(rectBrush, rect);
                }

                // Draw a red line across the rectangle
                using (var linePen = new Pen(Color.Red, 3))
                {
                    graphics.DrawLine(linePen, 20, 20, 140, 100);
                }

                // Fill an ellipse with a solid brush
                using (var ellipseBrush = new SolidBrush(Color.GreenYellow))
                {
                    var ellipseRect = new Rectangle(150, 50, 100, 80);
                    graphics.FillEllipse(ellipseBrush, ellipseRect);
                }

                // Draw and fill a triangle polygon
                using (var polyPen = new Pen(Color.Purple, 2))
                using (var polyBrush = new SolidBrush(Color.FromArgb(128, Color.Purple)))
                {
                    Point[] points = {
                        new Point(150, 150),
                        new Point(250, 150),
                        new Point(200, 100)
                    };
                    graphics.FillPolygon(polyBrush, points);
                    graphics.DrawPolygon(polyPen, points);
                }
            }

            // Save the bitmap as a JPEG file
            bitmap.Save(outputPath, ImageFormat.Jpeg);
            Console.WriteLine($"Image successfully saved to \"{outputPath}\"");
        }
    }
}
