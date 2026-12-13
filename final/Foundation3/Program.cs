using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Event> events = new List<Event>();

        Address address1 = new Address("525 S Center St", "Rexburg", "ID", "USA");
        events.Add(new Lecture("Intro to Robotics", "Learn how simple robots sense and move.", "Jan 15, 2027", "7:00 PM", address1, "Dr. Karen Lee", 120));

        Address address2 = new Address("88 Park Ave", "Idaho Falls", "ID", "USA");
        events.Add(new Reception("Winter Networking Night", "Meet local engineers and students.", "Jan 22, 2027", "6:30 PM", address2, "rsvp@networkingnight.com"));

        Address address3 = new Address("200 Riverside Dr", "Boise", "ID", "USA");
        events.Add(new OutdoorGathering("Community Snow Day", "Sledding, hot chocolate, and games.", "Feb 6, 2027", "11:00 AM", address3, "Sunny, 28 F"));

        foreach (Event e in events)
        {
            Console.WriteLine("--- Short Description ---");
            Console.WriteLine(e.GetShortDescription());
            Console.WriteLine();
            Console.WriteLine("--- Standard Details ---");
            Console.WriteLine(e.GetStandardDetails());
            Console.WriteLine();
            Console.WriteLine("--- Full Details ---");
            Console.WriteLine(e.GetFullDetails());
            Console.WriteLine();
            Console.WriteLine("==============================");
            Console.WriteLine();
        }
    }
}
