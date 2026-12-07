// Engineer calls: the second player in local 2-player mode.
// The driver drives, the engineer watches tyres, fuel and pit timing
// and calls the strategy. These are plain rules, not a strategy model.
using System;

namespace F1Game.Core
{
    public static class Engineer
    {
        public static string TyreCall(Car car)
        {
            if (car.WearPercent >= 80.0) return "Tyres are gone, box this lap.";
            if (car.WearPercent >= 65.0) return "Tyres are dropping off, plan a pit in the next 2 laps.";
            if (car.WearPercent >= 40.0) return "Tyres are wearing, grip is starting to go.";
            return "Tyres are fine.";
        }

        public static string FuelCall(Car car, int lapsLeft)
        {
            if (FuelModel.NeedsFuel(car.Fuel, lapsLeft)) return "Fuel is tight, lift and coast on the straights.";
            if (car.Fuel < lapsLeft * FuelModel.BurnPerLap + 10.0) return "Fuel is ok but watch it.";
            return "Fuel is fine.";
        }

        // Pit window: box now when wear is high or fuel will not last,
        // otherwise stay out. Returns true when the engineer calls a pit.
        public static bool CallPit(Car car, int lapsLeft)
        {
            return TyreModel.NeedsPit(car.WearPercent)
                || FuelModel.NeedsFuel(car.Fuel, lapsLeft);
        }

        public static string NextCompoundCall(Car car, int lapsLeft)
        {
            if (lapsLeft <= 2) return "Stay on softs to the end, no stop needed.";
            if (car.Compound == Compound.Soft) return "Box for mediums, they will last to the end.";
            return "Box for hards if the wear keeps climbing.";
        }
    }
}
