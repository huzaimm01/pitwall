// Arcade car physics. One car, one track distance, no lateral
// position model yet. Phase 1 is about speed feel, tyre and fuel
// management, not a full handling model.
using System;

namespace F1Game.Core
{
    public sealed class Car
    {
        public Car(string driver, Compound compound)
        {
            Driver = driver;
            Compound = compound;
            Fuel = FuelModel.StartFuel;
            TopSpeedKmh = 330.0;
            AccelMps2 = 12.0;
            BrakeMps2 = 28.0;
        }

        public string Driver { get; }
        public Compound Compound { get; set; }
        public double DistanceM { get; private set; }
        public int Lap { get; private set; } = 1;
        public double SpeedKmh { get; private set; }
        public double WearPercent { get; private set; }
        public double Fuel { get; private set; }
        public double TopSpeedKmh { get; set; }
        public double AccelMps2 { get; set; }
        public double BrakeMps2 { get; set; }
        public bool InPit { get; private set; }
        public double PitTimerS { get; private set; }
        public int PitStops { get; private set; }

        public double TotalDistanceM => (Lap - 1) * 5793.0 + DistanceM;

        public void Step(double dt, Track track, bool throttle, bool brake)
        {
            if (InPit)
            {
                PitTimerS -= dt;
                SpeedKmh = 0.0;
                if (PitTimerS <= 0.0)
                {
                    InPit = false;
                    WearPercent = 0.0;
                }
                return;
            }

            double target = track.TargetSpeedKmh(DistanceM, TopSpeedKmh);
            double grip = TyreModel.Grip(Compound, WearPercent);
            double speedMs = SpeedKmh / 3.6;
            double targetMs = target / 3.6 * grip;

            if (brake)
            {
                speedMs = Math.Max(0.0, speedMs - BrakeMps2 * dt);
            }
            else if (throttle)
            {
                speedMs = Math.Min(targetMs, speedMs + AccelMps2 * grip * dt);
            }
            else
            {
                speedMs = Math.Max(0.0, speedMs - 4.0 * dt);
            }

            // Drag caps speed at the grip limited target on straights.
            if (speedMs > targetMs && !brake) speedMs = targetMs;
            SpeedKmh = speedMs * 3.6;

            double prev = DistanceM;
            DistanceM += speedMs * dt;
            if (DistanceM >= track.LengthM)
            {
                DistanceM -= track.LengthM;
                Lap++;
                WearPercent = Math.Min(100.0, WearPercent + TyreModel.WearPerLap(Compound));
                Fuel = FuelModel.FuelLeft(Fuel, 1);
            }
            _ = prev;
        }

        // Arcade pit stop: 20 seconds stationary, fresh tyres, same compound.
        public void Pit(Compound next)
        {
            if (InPit) return;
            InPit = true;
            PitTimerS = 20.0;
            PitStops++;
            Compound = next;
        }

        public void ApplyUpgrade(double topSpeedBonusKmh, double wearBonus)
        {
            TopSpeedKmh += topSpeedBonusKmh;
            _ = wearBonus;
        }
    }
}
