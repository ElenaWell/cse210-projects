// Creative Enhancement:
// Established Toji Fitness Center as a branded exercise tracking system
// with a custom slogan and organized activity report presentation.

using System;

using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("========================================");
        Console.WriteLine("          TOJI FITNESS CENTER");
        Console.WriteLine("   Every Move Counts. Every Goal Matters.");
        Console.WriteLine("========================================");
        Console.WriteLine();
        Console.WriteLine("         EXERCISE ACTIVITY REPORT");
        Console.WriteLine();

        List<Activity> activities = new List<Activity>();

        Running running = new Running(new DateTime(2026, 11, 3), 30, 3.0);
        Cycling cycling = new Cycling(new DateTime(2026, 11, 4), 45, 15.0);
        Swimming swimming = new Swimming(new DateTime(2026, 11, 5), 40, 40);

        activities.Add(running);
        activities.Add(cycling);
        activities.Add(swimming);

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
            Console.WriteLine();
        }

        Console.WriteLine("========================================");
    }
}
