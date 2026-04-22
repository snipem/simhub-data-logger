using System.Windows;
using System.Windows.Media;

namespace SimhubDataLogger
{
    /// <summary>
    /// Builds the 3.5" floppy disk icon as a WPF DrawingImage — no external file needed.
    /// Matches the geometry in SettingsPanel.xaml's FloppyIcon resource.
    /// </summary>
    internal static class FloppyDiskIcon
    {
        public static DrawingImage Create()
        {
            var group = new DrawingGroup();

            Add(group, "#000000", Rr(0,   0,   100, 100, 8));   // body
            Add(group, "#FFFFFF", Rr(8,   8,   62,  44,  3));   // label area
            Add(group, "#000000", Rr(12,  22,  54,  2,   1));   // label line 1
            Add(group, "#000000", Rr(12,  30,  54,  2,   1));   // label line 2
            Add(group, "#000000", Rr(12,  38,  38,  2,   1));   // label line 3
            Add(group, "#000000", Rr(74,  8,   18,  44,  3));   // write-protect window
            Add(group, "#AAAAAA", Rr(75,  30,  16,  10,  2));   // write-protect slider
            Add(group, "#CCCCCC", Rr(16,  64,  68,  26,  3));   // metal shutter
            Add(group, "#000000", Rr(28,  69,  44,  13,  2));   // shutter slot

            return new DrawingImage(group);
        }

        private static void Add(DrawingGroup g, string hex, Geometry geom)
        {
            g.Children.Add(new GeometryDrawing(
                new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex)),
                null,
                geom));
        }

        private static RectangleGeometry Rr(double x, double y, double w, double h, double r = 0)
            => new RectangleGeometry(new Rect(x, y, w, h), r, r);
    }
}
