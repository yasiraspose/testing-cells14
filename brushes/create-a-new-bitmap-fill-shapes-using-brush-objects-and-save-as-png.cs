using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static void Main()
    {
        // Define output file path in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "shapes.png");

        try
        {
            // Create a bitmap to draw on
            using (var bitmap = new Bitmap(400, 300))
            {
                // Obtain a graphics object from the bitmap
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background
                    graphics.Clear(Color.White);

                    // Fill a red rectangle
                    using (var redBrush = new SolidBrush(Color.FromArgb(255, 200, 0, 0)))
                    {
                        graphics.FillRectangle(redBrush, new Rectangle(50, 50, 100, 80));
                    }

                    // Fill a blue ellipse
                    using (var blueBrush = new SolidBrush(Color.FromArgb(255, 0, 0, 200)))
                    {
                        graphics.FillEllipse(blueBrush, new RectangleF(200, 50, 120, 80));
                    }

                    // Fill a semi‑transparent green pie
                    using (var greenBrush = new SolidBrush(Color.FromArgb(128, 0, 200, 0)))
                    {
                        graphics.FillPie(greenBrush, new Rectangle(50, 150, 100, 100), 0, 120);
                    }

                    // Draw a black arc around the ellipse area
                    using (var pen = new Pen(Color.Black, 2))
                    {
                        graphics.DrawArc(pen, new RectangleF(200, 150, 120, 80), 45, 270);
                    }
                }

                // Save the bitmap as PNG
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // Verify that the file was created and is not empty
            if (File.Exists(outputPath) && new FileInfo(outputPath).Length > 0)
            {
                Console.WriteLine($"Image saved successfully to: {outputPath}");
            }
            else
            {
                Console.Error.WriteLine("Image file was not created or is empty.");
            }
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report them
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
            Console.Error.WriteLine(ex.StackTrace);
        }
    }
}
