
using System;

class Program
{
    // EXCEEDING REQUIREMENTS:
    // I added a persistent activity log that tracks the number
    // of completed sessions and the total time spent on each
    // mindfulness activity. The statistics are saved to a text
    // file and loaded when the program starts again.
    //
    // I also added a menu option to view mindfulness statistics.
    // Reflection questions and reflection/listing prompts do not
    // repeat until all available options have been used.
    //
    // Additionally, I added input validation for the activity
    // duration and improved the listing activity so that it
    // automatically ends when the requested time expires.

    static void Main(string[] args)
    {
        BreathingActivity breathing = new BreathingActivity();
        ReflectingActivity reflecting = new ReflectingActivity();
        ListingActivity listing = new ListingActivity();

        ActivityLog log = new ActivityLog();

        string choice = "";

        while (choice != "5")
        {
            Console.Clear();

            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. View mindfulness statistics");
            Console.WriteLine("  5. Quit");
            Console.Write("Select a choice from the menu: ");

            choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    breathing.Run();

                    log.RecordActivity(
                        breathing.GetName(),
                        breathing.GetDuration()
                    );
                    break;

                case "2":
                    reflecting.Run();

                    log.RecordActivity(
                        reflecting.GetName(),
                        reflecting.GetDuration()
                    );
                    break;

                case "3":
                    listing.Run();

                    log.RecordActivity(
                        listing.GetName(),
                        listing.GetDuration()
                    );
                    break;

                case "4":
                    log.DisplayStatistics();
                    break;

                case "5":
                    Console.WriteLine();
                    Console.WriteLine(
                        "Thank you for taking time to practice mindfulness!"
                    );
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    Console.WriteLine("Press Enter to continue.");
                    Console.ReadLine();
                    break;
            }
        }
    }
}
