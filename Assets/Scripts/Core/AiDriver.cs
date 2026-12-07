// AI drivers. Each one has a skill level from 0.7 to 1.0 that scales
// its corner speed, plus a small rubber band so the field does not
// spread out into a procession.
using System;

namespace F1Game.Core
{
    public sealed class AiDriver
    {
        public AiDriver(string name, double skill)
        {
            Name = name;
            Skill = Math.Clamp(skill, 0.7, 1.0);
            Car = new Car(name, Compound.Medium);
        }

        public string Name { get; }
        public double Skill { get; }
        public Car Car { get; }

        // Rubber band: faster when far behind the leader, slower when far ahead.
        public double RubberBand(double gapSeconds)
        {
            if (gapSeconds > 5.0) return 1.02;
            if (gapSeconds < -5.0) return 0.98;
            return 1.0;
        }

        public void Step(double dt, Track track, double gapToLeaderSeconds)
        {
            double band = RubberBand(gapToLeaderSeconds);
            double savedTop = Car.TopSpeedKmh;
            Car.TopSpeedKmh = savedTop * Skill * band;
            Car.Step(dt, track, throttle: true, brake: false);
            Car.TopSpeedKmh = savedTop;
        }
    }
}
