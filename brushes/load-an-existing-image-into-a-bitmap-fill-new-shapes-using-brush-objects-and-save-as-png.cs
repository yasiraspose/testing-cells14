using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

class Program
{
    static int Main()
    {
        // Define temporary file paths in the system's temp folder
        string tempFolder = Path.GetTempPath();
        string inputPath = Path.Combine(tempFolder, "aspose_input.bmp");
        string outputPath = Path.Combine(tempFolder, "aspose_output.png");

        try
        {
            // ------------------------------------------------------------
            // Step 1: Create a simple source image (200x200, light gray)
            // ------------------------------------------------------------
            using (Bitmap sourceBitmap = new Bitmap(200, 200))
            {
                using (Graphics g = Graphics.FromImage(sourceBitmap))
                {
                    // Fill the whole canvas with a light gray background
                    g.Clear(Color.LightGray);
                }

                // Save the source image as BMP (any format works for loading later)
                sourceBitmap.Save(inputPath, ImageFormat.Bmp);
            }

            // ------------------------------------------------------------
            // Step 2: Load the existing image into a new Bitmap instance
            // ------------------------------------------------------------
            using (Bitmap bitmap = new Bitmap(inputPath))
            {
                // --------------------------------------------------------
                // Step 3: Obtain a Graphics object to draw on the bitmap
                // --------------------------------------------------------
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // ----------------------------------------------------
                    // Step 4: Fill new shapes using Brush objects
                    // ----------------------------------------------------
                    // Semi‑transparent red rectangle
                    using (SolidBrush redBrush = new SolidBrush(Color.FromArgb(128, Color.Red)))
                    {
                        graphics.FillRectangle(redBrush, new Rectangle(20, 20, 80, 60));
                    }

                    // Solid green ellipse
                    using (SolidBrush greenBrush = new SolidBrush(Color.Green))
                    {
                        graphics.FillEllipse(greenBrush, new RectangleF(120, 30, 60, 80));
                    }

                    // Semi‑transparent blue polygon (triangle)
                    using (SolidBrush blueBrush = new SolidBrush(Color.FromArgb(180, Color.Blue)))
                    {
                        Point[] triangle = new Point[]
                        {
                            new Point(60, 150),
                            new Point(150, 150),
                            new Point(105, 100)
                        };
                        graphics.FillPolygon(blueBrush, triangle);
                    }
                }

                // --------------------------------------------------------
                // Step 5: Save the modified bitmap as PNG
                // --------------------------------------------------------
                bitmap.Save(outputPath, ImageFormat.Png);
            }

            // ------------------------------------------------------------
            // Step 6: Verify that the output file exists and report success
            // ------------------------------------------------------------
            if (File.Exists(outputPath))
            {
                FileInfo info = new FileInfo(outputPath);
                Console.WriteLine($"Image successfully saved to: {outputPath}");
                Console.WriteLine($"File size: {info.Length} bytes");
                return 0; // success
            }
            else
            {
                Console.Error.WriteLine("Failed to create the output PNG file.");
                return 1;
            }
        }
        catch (Exception ex)
        {
            // Do not swallow exceptions – report them and exit with error code
            Console.Error.WriteLine("An error occurred:");
            Console.Error.WriteLine(ex.Message);
            Console.Error.WriteLine(ex.StackTrace);
            return 1;
        }
        finally
        {
            // Clean up temporary files (optional – comment out if you want to inspect them)
            try { if (File.Exists(inputPath)) File.Delete(inputPath); } catch { }
            // Note: output file is left for the user to inspect
        }
    }
}
