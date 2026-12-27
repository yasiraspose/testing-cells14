using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

class Program
{
    static int Main()
    {
        const int width = 200;
        const int height = 200;
        const string outputFileName = "output.gif";

        try
        {
            // Create a new bitmap with 32‑bpp ARGB pixel format
            using (var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            {
                // Obtain a graphics object for drawing
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Clear background to white
                    graphics.Clear(Color.White);

                    // Fill an ellipse with a solid blue brush
                    using (var blueBrush = new SolidBrush(Color.FromArgb(255, 30, 144, 255))) // DodgerBlue
                    {
                        graphics.FillEllipse(blueBrush, 20, 20, 160, 120);
                    }

                    // Fill a rectangle with a semi‑transparent red brush
                    using (var redBrush = new SolidBrush(Color.FromArgb(128, 255, 0, 0))) // 50% transparent red
                    {
                        graphics.FillRectangle(redBrush, 50, 100, 100, 80);
                    }

                    // Draw a black outline around the ellipse
                    using (var blackPen = new Pen(Color.Black, 2))
                    {
                        graphics.DrawEllipse(blackPen, 20, 20, 160, 120);
                    }
                }

                // Save the bitmap as a GIF file
                bitmap.Save(outputFileName, ImageFormat.Gif);
            }

            // Verify that the file was created and has content
            if (!File.Exists(outputFileName))
                throw new FileNotFoundException($"Failed to create the output file '{outputFileName}'.");

            var fileInfo = new FileInfo(outputFileName);
            if (fileInfo.Length == 0)
                throw new InvalidDataException($"The output file '{outputFileName}' is empty.");

            Console.WriteLine($"Image successfully created and saved as '{outputFileName}'. Size: {fileInfo.Length} bytes.");
            return 0; // success
        }
        catch (Exception ex)
        {
            // Report any error without swallowing it
            Console.Error.WriteLine("An error occurred while generating the GIF image:");
            Console.Error.WriteLine(ex);
            return 1; // indicate failure
        }
    }
}
