// Race state: laps, positions, timing, pit stops.
// One player car plus AI cars, all on the same track.
using System;
using System.Collections.Generic;
using System.Linq;

namespace F1Game.Core
{
    public sealed class RaceEntry
    {
        public RaceEntry(Car car) { Car = car; }
        public Car Car { get; }
        public double TotalDistanceM(Track track) =>
            (Car.Lap - 1) * track.LengthM + Car.DistanceM;
    }

    public sealed class Race
    {
        public Race(Track track, Car player, IReadOnlyList<AiDriver> ai)
        {
            Track = track;
            Player = player;
            Ai = ai;
            Entries = new List<RaceEntry> { new RaceEntry(player) };
            foreach (var a in ai) Entries.Add(new RaceEntry(a.Car));
        }

        public Track Track { get; }
        public Car Player { get; }
        public IReadOnlyList<AiDriver> Ai { get; }
        public List<RaceEntry> Entries { get; }
        public double ElapsedS { get; private set; }
        public bool Finished => Player.Lap > Track.Laps;

        public void Step(double dt, bool throttle, bool brake)
        {
            if (Finished) return;
            ElapsedS += dt;
            Player.Step(dt, Track, throttle, brake);
            double leader = Entries.Max(e => e.TotalDistanceM(Track));
            foreach (var a in Ai)
            {
                double aiTotal = (a.Car.Lap - 1) * Track.LengthM + a.Car.DistanceM;
                double gap = (leader - aiTotal) / 80.0;
                a.Step(dt, Track, gap);
            }
        }

        public int PositionOf(Car car)
        {
            var ordered = Entries.OrderByDescending(e => e.TotalDistanceM(Track)).ToList();
            return ordered.FindIndex(e => e.Car == car) + 1;
        }

        public IReadOnlyList<string> Standings()
        {
            return Entries
                .OrderByDescending(e => e.TotalDistanceM(Track))
                .Select((e, i) => $"{i + 1}. {e.Car.Driver} lap {e.Car.Lap} wear {e.Car.WearPercent:F0}% fuel {e.Car.Fuel:F0}")
                .ToList();
        }

        // F1 points for the top 10, in finishing order.
        public static readonly int[] Points = { 25, 18, 15, 12, 10, 8, 6, 4, 2, 1 };

        public int PointsForPosition(int position)
        {
            if (position < 1 || position > 10) return 0;
            return Points[position - 1];
        }
    }
}
