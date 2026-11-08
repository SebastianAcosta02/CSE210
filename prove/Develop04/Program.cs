using System;

// Exceeding requirements:
// - The Reflecting activity doesn't repeat a question during the activity
//   until all of the questions have been used once.
// - The program keeps track of how many activities you finished, and tells
//   you the total when you quit.

class Program
{
    static void Main(string[] args)
    {
        int activitiesDone = 0;
        string choice = "";

        while (choice != "4")
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine() ?? "4";

            if (choice == "1")
            {
                BreathingActivity breathing = new BreathingActivity();
                breathing.Run();
                activitiesDone++;
            }
            else if (choice == "2")
            {
                ReflectingActivity reflecting = new ReflectingActivity();
                reflecting.Run();
                activitiesDone++;
            }
            else if (choice == "3")
            {
                ListingActivity listing = new ListingActivity();
                listing.Run();
                activitiesDone++;
            }
        }

        Console.WriteLine("You completed " + activitiesDone + " activities this session. Goodbye!");
    }
}
