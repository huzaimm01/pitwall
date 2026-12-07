// Career skeleton. A season is 5 rounds at Monza in Phase 1, with
// different starting compounds and weather labels only. Points use
// the real F1 system, 25 for a win down to 1 for 10th. Upgrades are
// simple: top speed, tyre life, fuel efficiency, bought with upgrade
// points earned from race finishes. Save and load are plain JSON.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace F1Game.Core
{
    public sealed class CareerSave
    {
        public int Round { get; set; }
        public int Points { get; set; }
        public int UpgradePoints { get; set; }
        public int TopSpeedLevel { get; set; }
        public int TyreLevel { get; set; }
        public int FuelLevel { get; set; }
        public List<int> Results { get; set; } = new();
    }

    public sealed class Career
    {
        public const int SeasonRounds = 5;
        public static readonly string[] RoundNames =
        {
            "Monza, dry", "Monza, dry", "Monza, light rain",
            "Monza, dry", "Monza, night",
        };

        public Career()
        {
            Save = new CareerSave();
        }

        public CareerSave Save { get; private set; }

        public string CurrentRoundName => RoundNames[Save.Round % SeasonRounds];

        public void FinishRace(int position)
        {
            int pts = position switch
            {
                1 => 25, 2 => 18, 3 => 15, 4 => 12, 5 => 10,
                6 => 8, 7 => 6, 8 => 4, 9 => 2, 10 => 1,
                _ => 0,
            };
            Save.Points += pts;
            Save.UpgradePoints += Math.Max(1, 6 - position);
            Save.Results.Add(position);
            Save.Round++;
        }

        public bool BuyTopSpeed()
        {
            if (Save.UpgradePoints < 2) return false;
            Save.UpgradePoints -= 2;
            Save.TopSpeedLevel++;
            return true;
        }

        public bool BuyTyreLife()
        {
            if (Save.UpgradePoints < 2) return false;
            Save.UpgradePoints -= 2;
            Save.TyreLevel++;
            return true;
        }

        public bool BuyFuelEfficiency()
        {
            if (Save.UpgradePoints < 2) return false;
            Save.UpgradePoints -= 2;
            Save.FuelLevel++;
            return true;
        }

        public double TopSpeedBonusKmh => Save.TopSpeedLevel * 3.0;

        public void SaveTo(string path)
        {
            var sb = new StringBuilder();
            sb.Append("{\"Round\":").Append(Save.Round);
            sb.Append(",\"Points\":").Append(Save.Points);
            sb.Append(",\"UpgradePoints\":").Append(Save.UpgradePoints);
            sb.Append(",\"TopSpeedLevel\":").Append(Save.TopSpeedLevel);
            sb.Append(",\"TyreLevel\":").Append(Save.TyreLevel);
            sb.Append(",\"FuelLevel\":").Append(Save.FuelLevel);
            sb.Append(",\"Results\":[");
            for (int i = 0; i < Save.Results.Count; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append(Save.Results[i]);
            }
            sb.Append("]}");
            File.WriteAllText(path, sb.ToString());
        }

        public void LoadFrom(string path)
        {
            var json = File.ReadAllText(path);
            var save = new CareerSave();
            save.Round = ReadInt(json, "Round");
            save.Points = ReadInt(json, "Points");
            save.UpgradePoints = ReadInt(json, "UpgradePoints");
            save.TopSpeedLevel = ReadInt(json, "TopSpeedLevel");
            save.TyreLevel = ReadInt(json, "TyreLevel");
            save.FuelLevel = ReadInt(json, "FuelLevel");
            int start = json.IndexOf("\"Results\":[", StringComparison.Ordinal);
            if (start >= 0)
            {
                int open = json.IndexOf('[', start);
                int close = json.IndexOf(']', open);
                if (open >= 0 && close > open)
                {
                    string inner = json.Substring(open + 1, close - open - 1).Trim();
                    if (inner.Length > 0)
                    {
                        foreach (string part in inner.Split(','))
                        {
                            if (int.TryParse(part.Trim(), out int value)) save.Results.Add(value);
                        }
                    }
                }
            }
            Save = save;
        }

        private static int ReadInt(string json, string key)
        {
            string marker = "\"" + key + "\":";
            int at = json.IndexOf(marker, StringComparison.Ordinal);
            if (at < 0) return 0;
            int i = at + marker.Length;
            while (i < json.Length && (json[i] == ' ' || json[i] == '\t')) i++;
            int j = i;
            if (j < json.Length && json[j] == '-') j++;
            while (j < json.Length && char.IsDigit(json[j])) j++;
            return int.TryParse(json.Substring(i, j - i), out int value) ? value : 0;
        }
    }
}
