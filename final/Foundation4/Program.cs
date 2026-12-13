using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();

        activities.Add(new Running("03 Nov 2026", 30, 5.0));
        activities.Add(new Cycling("04 Nov 2026", 45, 20.0));
        activities.Add(new Swimming("05 Nov 2026", 30, 40));

        // same GetSummary() call works for every kind of activity
        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}
