// Tyre and fuel model. Arcade numbers, not real F1 data.
// Wear is percent per lap, grip falls as wear rises, and a pit stop
// fits a fresh set. Fuel burn is per lap, in the same arcade units.
using System;

namespace F1Game.Core
{
    public enum Compound { Soft, Medium, Hard }

    public static class TyreModel
    {
        public static double WearPerLap(Compound c)
        {
            return c switch
            {
                Compound.Soft => 12.0,
                Compound.Medium => 8.0,
                Compound.Hard => 5.0,
                _ => 8.0,
            };
        }

        // Base grip by compound: soft is fastest when fresh, hard lasts.
        public static double BaseGrip(Compound c)
        {
            return c switch
            {
                Compound.Soft => 1.00,
                Compound.Medium => 0.97,
                Compound.Hard => 0.94,
                _ => 0.97,
            };
        }

        // Grip falls linearly with wear, and drops off a cliff past 80%.
        public static double Grip(Compound c, double wearPercent)
        {
            double grip = BaseGrip(c) * (1.0 - wearPercent * 0.004);
            if (wearPercent > 80.0) grip -= (wearPercent - 80.0) * 0.01;
            return Math.Max(0.60, grip);
        }

        public static bool NeedsPit(double wearPercent)
        {
            return wearPercent >= 65.0;
        }
    }

    public static class FuelModel
    {
        public const double StartFuel = 100.0;
        public const double BurnPerLap = 1.8;

        public static double FuelLeft(double start, int lapsDone)
        {
            return Math.Max(0.0, start - lapsDone * BurnPerLap);
        }

        public static bool NeedsFuel(double fuel, int lapsLeft)
        {
            return fuel < lapsLeft * BurnPerLap + 2.0;
        }
    }
}
