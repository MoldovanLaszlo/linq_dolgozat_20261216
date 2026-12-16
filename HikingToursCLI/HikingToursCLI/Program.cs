using HikingToursCLI;
using System.Linq;
using System.Text;

// 0.feladat
List<Tour> list_tours  = new List<Tour>();
FileStream fs = new FileStream("tours.csv", FileMode.Open);
StreamReader sr = new StreamReader(fs, Encoding.UTF8);
sr.ReadLine();
while (sr.EndOfStream)
{
    Tour t = new Tour(sr.ReadLine());
    list_tours.Add(t);
}

// 1.feladat
var tour_number = list_tours.Count();
Console.WriteLine($"Túrák száma: {tour_number}");
 
// 2.feladat
var sum_part = (from s in list_tours select s.Participants).Sum();
Console.WriteLine($"Összes résztvevő: {sum_part}");
// ez a feldat megoldás nem ai, de nem is a mmicrosoft dokumentációból származik.
// https://www.csharp-examples.net/linq-sum/

// 3.feladat
var max_length = list_tours.Max(m => m.Dist_km);
Console.WriteLine($"A leghosszabb túra: {max_length}");

// 4.feladat
var avg_dist = Math.Round(list_tours.Average(a => a.Dist_km), 2);
Console.WriteLine($"Az átlagos táv: {avg_dist}");

// 5.feladat
var morethan = list_tours.FirstOrDefault(x => x.Participants > 30);
Console.WriteLine("{0} olyan túra, amelyen 30 főnél többen vettekrészt", string.IsNullOrEmpty(morethan) ? "Nem volt" : "Volt");


Console.ReadKey();