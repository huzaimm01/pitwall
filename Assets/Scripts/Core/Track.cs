// Monza, simplified for Phase 1. Verified facts: 5.793 km, 11 turns,
// clockwise, 53 laps for a Grand Prix. Corner names and order are real.
// Distances along the lap and corner target speeds are arcade
// approximations, not official sector data. They are tuned for fun,
// not for matching real lap times.
using System;
using System.Collections.Generic;

namespace F1Game.Core
{
    public sealed class Corner
    {
        public Corner(string name, int turn, double distanceM, double targetSpeedKmh)
        {
            Name = name;
            Turn = turn;
            DistanceM = distanceM;
            TargetSpeedKmh = targetSpeedKmh;
        }

        public string Name { get; }
        public int Turn { get; }
        public double DistanceM { get; }
        public double TargetSpeedKmh { get; }
    }

    public sealed class Track
    {
        public Track(string name, double lengthM, IReadOnlyList<Corner> corners, int laps)
        {
            Name = name;
            LengthM = lengthM;
            Corners = corners;
            Laps = laps;
        }

        public string Name { get; }
        public double LengthM { get; }
        public IReadOnlyList<Corner> Corners { get; }
        public int Laps { get; }

        public static Track Monza(int laps = 5)
        {
            // Phase 1 uses a 5 lap arcade race, not the 53 lap Grand Prix.
            return new Track("Monza", 5793.0, new[]
            {
                new Corner("Variante del Rettifilo", 1, 1150.0, 80.0),
                new Corner("Curva Grande", 3, 1500.0, 260.0),
                new Corner("Variante della Roggia", 4, 2050.0, 90.0),
                new Corner("Lesmo 1", 6, 2700.0, 170.0),
                new Corner("Lesmo 2", 7, 2950.0, 180.0),
                new Corner("Variante Ascari", 8, 3850.0, 170.0),
                new Corner("Curva Parabolica", 11, 4950.0, 200.0),
            }, laps);
        }

        // Distance to the next corner ahead of a given lap distance.
        public Corner? NextCorner(double distanceM)
        {
            double d = distanceM % LengthM;
            foreach (var c in Corners)
            {
                if (c.DistanceM > d) return c;
            }
            return Corners[0];
        }

        // Target speed at a given lap distance: the next corner target,
        // or top speed when no corner is close ahead.
        public double TargetSpeedKmh(double distanceM, double topSpeedKmh)
        {
            var next = NextCorner(distanceM);
            if (next == null) return topSpeedKmh;
            double d = distanceM % LengthM;
            double gap = next.DistanceM - d;
            if (gap < 0) gap += LengthM;
            if (gap > 400.0) return topSpeedKmh;
            // Brake in: blend from top speed to corner speed over 400 m.
            double t = gap / 400.0;
            return next.TargetSpeedKmh + (topSpeedKmh - next.TargetSpeedKmh) * t;
        }
    }
}
