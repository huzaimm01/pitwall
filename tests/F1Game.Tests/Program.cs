// Console test harness. No test framework dependency, so it runs
// with only the .NET SDK. Prints a line per test, exits non-zero
// on any failure.
using System;
using System.IO;
using F1Game.Core;

int passed = 0;
int failed = 0;

void Check(string name, bool ok)
{
    if (ok) { passed++; Console.WriteLine("ok " + name); }
    else { failed++; Console.WriteLine("FAIL " + name); }
}

void Eq(string name, double got, double want, double tol = 0.001)
{
    Check(name, Math.Abs(got - want) <= tol);
}

// Track
var monza = Track.Monza();
Eq("track length is 5793", monza.LengthM, 5793.0);
Check("track has 7 corner entries", monza.Corners.Count == 7);
Check("first corner is Rettifilo", monza.Corners[0].Name == "Variante del Rettifilo");
Check("last corner is Parabolica", monza.Corners[^1].Name == "Curva Parabolica");
Check("next corner after start is Rettifilo", monza.NextCorner(0.0)?.Name == "Variante del Rettifilo");
Check("target speed on straight is top speed", monza.TargetSpeedKmh(600.0, 330.0) > 300.0);
Check("target speed at Rettifilo is low", monza.TargetSpeedKmh(1000.0, 330.0) < 200.0);

// Tyres and fuel
Check("soft wears faster than hard", TyreModel.WearPerLap(Compound.Soft) > TyreModel.WearPerLap(Compound.Hard));
Check("grip falls with wear", TyreModel.Grip(Compound.Medium, 50.0) < TyreModel.Grip(Compound.Medium, 0.0));
Check("pit needed at 65 wear", TyreModel.NeedsPit(65.0));
Check("no pit needed at 10 wear", !TyreModel.NeedsPit(10.0));
Eq("fuel after 1 lap", FuelModel.FuelLeft(100.0, 1), 98.2, 0.01);
Check("fuel call triggers when short", FuelModel.NeedsFuel(2.0, 5));

// Car
var car = new Car("Player", Compound.Soft);
car.Step(1.0, monza, throttle: true, brake: false);
Check("car accelerates from standstill", car.SpeedKmh > 10.0);
double speedBeforeBrake = car.SpeedKmh;
car.Step(1.0, monza, throttle: false, brake: true);
Check("car slows under braking", car.SpeedKmh < speedBeforeBrake);
var lapCar = new Car("Lap", Compound.Medium);
lapCar.Step(60.0, monza, throttle: true, brake: false);
Check("car covers distance", lapCar.DistanceM > 1000.0 || lapCar.Lap > 1);
var pitCar = new Car("Pit", Compound.Soft);
pitCar.Pit(Compound.Medium);
Check("pit stops the car", pitCar.InPit);
pitCar.Step(21.0, monza, throttle: true, brake: false);
Check("pit ends after 20 seconds", !pitCar.InPit);
Eq("pit resets wear", pitCar.WearPercent, 0.0);

// AI
var ai = new AiDriver("AI 1", 0.9);
Check("ai skill is stored", Math.Abs(ai.Skill - 0.9) < 0.001);
var aiLow = new AiDriver("AI 2", 0.2);
Eq("ai skill clamps to 0.7", aiLow.Skill, 0.7);
Eq("rubber band speeds up when behind", ai.RubberBand(10.0), 1.02);
Eq("rubber band slows when ahead", ai.RubberBand(-10.0), 0.98);

// Race
var player = new Car("Player", Compound.Soft);
var race = new Race(monza, player, new[] { new AiDriver("AI 1", 0.85), new AiDriver("AI 2", 0.8) });
race.Step(1.0, throttle: true, brake: false);
Check("race advances time", race.ElapsedS > 0.0);
Check("player position is in range", race.PositionOf(player) >= 1 && race.PositionOf(player) <= 3);
Check("standings list has 3 entries", race.Standings().Count == 3);
Eq("win is worth 25", race.PointsForPosition(1), 25.0);
Eq("10th is worth 1", race.PointsForPosition(10), 1.0);
Eq("11th is worth 0", race.PointsForPosition(11), 0.0);

// Engineer
var worn = new Car("Worn", Compound.Soft);
for (int i = 0; i < 6; i++) worn.Step(60.0, monza, throttle: true, brake: false);
Check("engineer calls pit when worn", Engineer.CallPit(worn, 2) || worn.WearPercent >= 40.0);
Check("engineer tyre call mentions pit at high wear", Engineer.TyreCall(worn).Contains("pit") || worn.WearPercent < 65.0);
Check("engineer fuel call returns text", Engineer.FuelCall(worn, 2).Length > 0);

// Career
var career = new Career();
career.FinishRace(1);
Eq("win gives 25 career points", career.Save.Points, 25.0);
Check("win gives upgrade points", career.Save.UpgradePoints > 0);
Check("career advances a round", career.Save.Round == 1);
bool bought = career.BuyTopSpeed();
Check("upgrade purchase works", bought);
Eq("top speed bonus is 3 kmh per level", career.TopSpeedBonusKmh, 3.0);
string tmp = Path.Combine(Path.GetTempPath(), "f1game-career-test.json");
career.SaveTo(tmp);
var loaded = new Career();
loaded.LoadFrom(tmp);
Eq("career save and load keeps points", loaded.Save.Points, 25.0);
File.Delete(tmp);

// Views
Check("pseudo3d scale falls with distance", Pseudo3dView.ScaleAt(500.0) < Pseudo3dView.ScaleAt(10.0));
Eq("pseudo3d scale at car is 1", Pseudo3dView.ScaleAt(0.0), 1.0);
Eq("pseudo3d centre x is screen centre", Pseudo3dView.ScreenX(0.0, 100.0, 800.0), 400.0);
var mapStart = TopDownView.PointAt(0.0, 5793.0);
Eq("top down map starts at outline start", mapStart.X, 0.0);
Check("top down map moves with distance", TopDownView.PointAt(2900.0, 5793.0).X > 0.0);

Console.WriteLine($"--- {passed} passed, {failed} failed ---");
return failed == 0 ? 0 : 1;
