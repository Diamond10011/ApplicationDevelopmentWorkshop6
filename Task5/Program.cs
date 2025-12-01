namespace Task5;

using System;
using System.Linq;
using System.Collections.Generic;

public class Program
{
    public static void Main(string[] args)
    {
        // Task 1: Aggregation Operator - Cashier sales
        Console.WriteLine("=== Task 1: Aggregation Operator ===");
        // Creating list of cashier sales
        var sales = new List<CashierSale>
        {
            new("Aisha", 1250.50m),
            new("Bishal", 980.00m),
            new("Carla", 1530.75m),
            new("Deepak", 760.25m),
            new("Esha", 1100.00m),
        };
        // Calculating aggregation values
        int cashierCount = sales.Count;
        decimal totalSales = sales.Sum(s => s.Sales);
        decimal maxSales = sales.Max(s => s.Sales);
        decimal minSales = sales.Min(s => s.Sales);
        double avgSales = (double)sales.Average(s => s.Sales);

        Console.WriteLine($"Number of cashiers: {cashierCount}");
        Console.WriteLine($"Total sales: Rs. {totalSales:F2}");
        Console.WriteLine($"Highest sale: Rs. {maxSales:F2}");
        Console.WriteLine($"Lowest sale: Rs. {minSales:F2}");
        Console.WriteLine($"Average sale: Rs. {avgSales:F2}");

        // Task 2: Quantifier Operators (Any / All)
        Console.WriteLine("\n=== Task 2: Quantifier Operators (Any / All) ===");
        // Creating list of applicants
        var applicants = new List<Applicant>
        {
            new ("Asha", 19),
            new ("Bibek", 17),
            new ("Chandra", 20),
            new ("Dina", 18),
            new ("Evan", 16)
        };

        bool anyUnder18 = applicants.Any(a => a.Age < 18);
        bool allAbove16 = applicants.All(a => a.Age > 16);

        Console.WriteLine($"Is there any applicant under 18? {anyUnder18}");
        Console.WriteLine($"Are all applicants above 16? {allAbove16}");

        // Task 3: Element Operators (First, Last, FirstOrDefault)
        Console.WriteLine("\n=== Task 3: Element Operators (First / Last / FirstOrDefault) ===");
        // Creating list of songs
        var songs = new List<Song>
        {
            new ("Intro", 120),
            new ("Rise Up", 240),
            new ("Deep Journey", 305),
            new ("Interlude", 90),
            new ("Epic Finale", 720)
        };

        var firstSong = songs.First();
        var lastSong = songs.Last();
        var firstAbove4Min = songs.FirstOrDefault(s => s.DurationSeconds > 4 * 60);
        var firstAbove10Min = songs.FirstOrDefault(s => s.DurationSeconds > 10 * 60);
        // Displaying results
        Console.WriteLine($"First song: {firstSong.Title} ({firstSong.FormatDuration()})");
        Console.WriteLine($"Last song: {lastSong.Title} ({lastSong.FormatDuration()})");
        Console.WriteLine($"First song longer than 4 minutes: {(firstAbove4Min != null ? firstAbove4Min.Title + " (" + firstAbove4Min.FormatDuration() + ")" : "None")}");
        Console.WriteLine($"First song longer than 10 minutes (safe): {(firstAbove10Min != null ? firstAbove10Min.Title + " (" + firstAbove10Min.FormatDuration() + ")" : "None")}");
    }
}