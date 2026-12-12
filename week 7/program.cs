
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();

        Running running = new Running(
            new DateTime(2026, 12, 9), 30, 3.0);

        Cycling cycling = new Cycling(
            new DateTime(2026, 12, 10), 45, 16.0);

        Swimming swimming = new Swimming(
            new DateTime(2026, 12, 11), 30, 40);

        activities.Add(running);
        activities.Add(cycling);
        activities.Add(swimming);

        Console.WriteLine("Exercise Tracking Summary");
        Console.WriteLine("-------------------------");

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}
