using System;
using System.Collections.Generic;
using System.Text;

namespace HikingToursCLI
{
    internal class Tour
    {
        string name;
        string moutain;
        DateTime date;
        double dist_km;
        int lift_m;
        int participants;
        string guide;

        public string Name { get => name; set => name = value; }
        public string Moutain { get => moutain; set => moutain = value; }
        public DateTime Date { get => date; set => date = value; }
        public double Dist_km { get => dist_km; set => dist_km = value; }
        public int Lift_m { get => lift_m; set => lift_m = value; }
        public int Participants { get => participants; set => participants = value; }
        public string Guide { get => guide; set => guide = value; }

        public Tour(string row)
        {
            string[] items = row.Split(',');
            name = items[0];
            moutain = items[1];
            date = DateTime.Parse(items[2]);
            dist_km = double.Parse(items[3]);
            lift_m = int.Parse(items[4]);
            participants = int.Parse(items[5]);
            guide = items[6];
        }

    }
}
