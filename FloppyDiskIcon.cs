using System.Windows;
using System.Windows.Media;

namespace SimhubDataLogger
{
    // Icon derived from "3 5 floppy diskette.svg" by Qurren,
    // Wikimedia Commons — Public Domain.
    // https://commons.wikimedia.org/wiki/File:3_5_floppy_diskette.svg
    // Converted to monochrome WPF geometry; paths expressed in SVG document
    // coordinates and scaled to a 100×100 target via MatrixTransform.
    internal static class FloppyDiskIcon
    {
        public static DrawingImage Create()
        {
            // SVG canvas: 668.27722 × 701.5965
            // Outer group:  translate(-132.26943, -328.11031)
            // Inner elements also carry translate(0, 308.2677), so their
            // local y-coordinates are shifted +308.2677 to reach document space.
            const double W = 668.27722, H = 701.5965;
            double sx = 100.0 / W, sy = 100.0 / H;

            var group = new DrawingGroup();
            // Single transform: SVG document coords → 100×100 space
            group.Transform = new MatrixTransform(
                sx,  0,
                0,   sy,
                -132.26943 * sx,
                -328.11031 * sy);

            // ── All coordinates below are SVG document coords ──

            // 1. Body — darkest tone
            //    Path element has translate(0,308.2677): y values = local + 308.2677
            group.Children.Add(Geo(Color.FromRgb(0x2D, 0x35, 0x3B),
                "M 137.44242,332.41780 " +
                "c 5.80716,-5.80716 20.5286,-3.244018 20.5286,-3.244018 " +
                "l 619.51752,0 " +
                "c 0,0 14.50156,-1.311524 19.15789,3.18591 " +
                "  4.05712,3.918671 3.35359,16.586114 3.35359,16.586114 " +
                "l 0,664.20769 " +
                "c 0,0 0.56917,10.122 -2.6273,13.33043 " +
                "  -3.21174,3.22375 -13.38414,2.68986 -13.38414,2.68986 " +
                "l -621.66973,0 -28.98552,-29.71015 0,-640.942028 " +
                "c 0,0 -2.80826,-19.18646 4.10909,-26.103808 z"));

            // 2. Label area — white, rounded rect
            //    rect local: x=209.09631, y=34.609047, w=523.46179, h=392.23584, r=20
            //    doc y = 34.609047 + 308.2677 = 342.876747
            group.Children.Add(Rect(Colors.White,
                209.09631, 342.876747, 523.46179, 392.23584, 20, 20));

            // 3. Metal shutter — medium grey with EvenOdd hole for the slot
            //    Outer rect local: (290.34375,481.9375) 350.5625×237
            //    Slot   local: M346,499.46875  85.34375×183.65625
            //    doc y: +308.2677
            group.Children.Add(Geo(Color.FromRgb(0x88, 0x88, 0x88),
                "F1 " +
                "M 290.34375,790.20520 L 290.34375,1027.20520 " +
                "L 640.90625,1027.20520 L 640.90625,790.20520 Z " +
                "M 346,807.73645 L 431.34375,807.73645 " +
                "L 431.34375,991.39270 L 346,991.39270 Z"));

            // 4. Write-protect notch windows — near-black squares on each side
            //    rect3603: local x=157.75159, y=70.411377 (has inner translate)
            //    doc y = 70.411377 + 308.2677 = 378.679077
            group.Children.Add(Rect(Color.FromRgb(0x1A, 0x1A, 0x1A),
                157.75159, 378.679077, 37.342163, 28.197144, 0, 0));

            //    rect3605: x=749.12952, y=378.67908 (no inner translate, already doc coords)
            group.Children.Add(Rect(Color.FromRgb(0x1A, 0x1A, 0x1A),
                749.12952, 378.67908, 37.342163, 28.197144, 0, 0));

            return new DrawingImage(group);
        }

        private static GeometryDrawing Geo(Color fill, string pathData)
            => new GeometryDrawing(
                new SolidColorBrush(fill), null,
                Geometry.Parse(pathData));

        private static GeometryDrawing Rect(Color fill,
            double x, double y, double w, double h, double rx, double ry)
            => new GeometryDrawing(
                new SolidColorBrush(fill), null,
                new RectangleGeometry(new Rect(x, y, w, h), rx, ry));
    }
}
