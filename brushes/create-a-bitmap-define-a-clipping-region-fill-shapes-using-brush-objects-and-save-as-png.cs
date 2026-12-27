using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Define output path relative to the executable directory
        string outputDir = Path.Combine(AppContext.BaseDirectory, "output");
        string outputPath = Path.Combine(outputDir, "clipped_shapes.png");

        try
        {
            // Ensure the output directory exists
            Directory.CreateDirectory(outputDir);

            // Create a bitmap with a known size and pixel format
            using (Bitmap bitmap = new Bitmap(400, 300, PixelFormat.Format32bppArgb))
            {
                // Obtain a Graphics object for drawing
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Optional: clear background to white
                    graphics.Clear(Color.White);

                    // Define a rectangular clipping region
                    Rectangle clipRect = new Rectangle(50, 50, 300, 200);
                    using (Region clipRegion = new Region(clipRect))
                    {
                        graphics.SetClip(clipRegion, CombineMode.Replace);

                        // Fill an ellipse inside the clipping region using a semi‑transparent red brush
                        using (SolidBrush redBrush = new SolidBrush(Color.FromArgb(128, Color.Red)))
                        {
                            graphics.FillEllipse(redBrush, new Rectangle(60, 60, 180, 120));
                        }

                        // Fill a rectangle overlapping the ellipse using a semi‑transparent blue brush
                        using (SolidBrush blueBrush = new SolidBrush(Color.FromArgb(128, Color.Blue)))
                        {
                            graphics.FillRectangle(blueBrush, new Rectangle(150, 100, 180, 120));
                        }

                        // Fill a triangle (polygon) using a solid green brush
                        using (SolidBrush greenBrush = new SolidBrush(Color.FromArgb(200, Color.Green)))
                        {
                            Point[] triangle = new Point[]
                            {
                                new Point(200, 70),
                                new Point(320, 180),
                                new Point(80, 180)
                            };
                            graphics.FillPolygon(greenBrush, triangle);
                        }
                    }

                    // Reset clipping to allow drawing a border around the whole image
                    graphics.ResetClip();

                    // Draw a black border around the bitmap
                    using (Pen blackPen = new Pen(Color.Black, 2))
                    {
                        graphics.DrawRectangle(blackPen, 0, 0, bitmap.Width - 1, bitmap.Height - 1);
                    }

                    // Save the result as PNG
                    bitmap.Save(outputPath, ImageFormat.Png);
                }
            }

            Console.WriteLine($"Image successfully saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors; do not swallow them silently
            Console.Error.WriteLine("An error occurred while creating the image:");
            Console.Error.WriteLine(ex);
            Environment.ExitCode = 1;
        }
    }
}
