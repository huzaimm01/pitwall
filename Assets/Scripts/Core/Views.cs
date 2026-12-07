// View math, kept free of Unity so it can be tested here.
// Driver view: pseudo-3D, OutRun style. Objects ahead of the car are
// projected with a scale that shrinks with distance.
// Engineer view: top-down map. Track distance maps to a point on a
// simplified Monza outline, which is an arcade shape, not a survey.
using System;

namespace F1Game.Core
{
    public static class Pseudo3dView
    {
        // Scale of a roadside object at a given distance ahead, in metres.
        // 1.0 at the car, falling with distance. Pure arcade math.
        public static double ScaleAt(double distanceAheadM)
        {
            if (distanceAheadM <= 0.0) return 1.0;
            return 1.0 / (1.0 + distanceAheadM / 120.0);
        }

        // Screen x for a point at a lateral offset, in metres, at a given depth.
        public static double ScreenX(double lateralM, double distanceAheadM, double screenWidth)
        {
            double scale = ScaleAt(distanceAheadM);
            return screenWidth / 2.0 + lateralM * scale * 40.0;
        }

        // Screen y for a point at a given depth. Horizon sits at 35% height.
        public static double ScreenY(double distanceAheadM, double screenHeight)
        {
            double scale = ScaleAt(distanceAheadM);
            return screenHeight * 0.35 + (1.0 - scale) * screenHeight * 0.55;
        }
    }

    public static class TopDownView
    {
        // Simplified Monza outline, arcade shape in km, clockwise.
        // Points are rough, for the engineer map only, not a track model.
        public static readonly (double X, double Y)[] Outline =
        {
            (0.0, 0.0), (1.1, 0.0), (1.3, 0.3), (1.6, 0.2),
            (2.1, 0.5), (2.6, 0.4), (2.9, 0.7), (3.4, 0.6),
            (3.9, 1.0), (4.4, 0.9), (4.8, 0.4), (5.0, 0.0),
            (4.2, -0.4), (2.5, -0.5), (1.0, -0.4),
        };

        // Map a lap distance in metres to a point on the outline.
        public static (double X, double Y) PointAt(double distanceM, double trackLengthM)
        {
            double t = (distanceM % trackLengthM) / trackLengthM;
            double pos = t * (Outline.Length - 1);
            int i = (int)Math.Floor(pos);
            if (i >= Outline.Length - 1) return Outline[^1];
            double f = pos - i;
            var a = Outline[i];
            var b = Outline[i + 1];
            return (a.X + (b.X - a.X) * f, a.Y + (b.Y - a.Y) * f);
        }
    }
}
