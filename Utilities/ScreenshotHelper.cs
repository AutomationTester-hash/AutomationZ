using System;
using System.Drawing;
using System.Drawing.Imaging;

namespace AutomationFramework.Utilities
{
    public static class ScreenshotHelper
    {
        public static string Capture(string stepName)
        {
            try
            {
                var bounds = System.Windows.Forms.Screen.PrimaryScreen.Bounds;
                using (var bitmap = new Bitmap(bounds.Width, bounds.Height))
                {
                    using (var g = Graphics.FromImage(bitmap))
                    {
                        g.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size);
                    }
                    string screenshotsDir = "Screenshots";
                    if (!System.IO.Directory.Exists(screenshotsDir))
                        System.IO.Directory.CreateDirectory(screenshotsDir);
                    string fileName = $"{screenshotsDir}/screenshot_{DateTime.Now:yyyyMMdd_HHmmss}_{stepName}.png";
                    bitmap.Save(fileName, ImageFormat.Png);
                    return fileName;
                }
            }
            catch (Exception ex)
            {
                AutomationFramework.Utilities.LoggerHelper.Logger?.Error($"Screenshot failed: {ex.Message}");
                return null;
            }
        }
    }
}
