// Enhancement 1: Activity History
// Each completed activity is saved to a text file with its date,
// activity name, and duration. Users can view their previous sessions.

// Enhancement 2: Encouragement Stuffie
// After each activity, a randomly selected encouraging message
// is displayed alongside an ASCII bear to motivate the user.
using System;

class Program
{
    static void Main(string[] args)
    {
        ActivityHistory history = new ActivityHistory();
        Encouragement encouragement = new Encouragement();
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        bool running = true;

        while (running)
        {
            Console.Clear();

            Console.WriteLine("===== MINDFULNESS PROGRAM =====");
            Console.WriteLine();
            Console.WriteLine("1. Start breathing activity");
            Console.WriteLine("2. Start reflection activity");
            Console.WriteLine("3. Start listing activity");
            Console.WriteLine("4. View activity history");
            Console.WriteLine("5. Quit");
            Console.WriteLine();
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    BreathingActivity breathing = new BreathingActivity();
                    breathing.Run();

                    history.SaveActivity(
                        "Breathing Activity",
                        breathing.GetDuration()
                    );

                    encouragement.ShowStuffie();
                    Console.WriteLine("Press Enter to return to the menu.");
                    Console.ReadLine();
                    break;

                case "2":
                    ReflectionActivity reflection = new ReflectionActivity();
                    reflection.Run();

                    history.SaveActivity(
                        "Reflection Activity",
                        reflection.GetDuration()
                    );

                    encouragement.ShowStuffie();
                    Console.WriteLine("Press Enter to return to the menu.");
                    Console.ReadLine();
                    break;

                case "3":
                    ListingActivity listing = new ListingActivity();
                    listing.Run();

                    history.SaveActivity(
                        "Listing Activity",
                        listing.GetDuration()
                    );

                    encouragement.ShowStuffie();
                    Console.WriteLine("Press Enter to return to the menu.");
                    Console.ReadLine();
                    break;

                case "4":
                    history.DisplayHistory();
                    break;

                case "5":
                    Console.WriteLine();
                    Console.WriteLine("Thank you for taking time for yourself. Goodbye!");
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please select 1-5.");
                    Thread.Sleep(1500);
                    break;
            }
        }
    }
}
