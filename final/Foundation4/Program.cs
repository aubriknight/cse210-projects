using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();

        activities.Add(
            new Running("03 Nov 2026", 30, 3.0));

        activities.Add(
            new Cycling("04 Nov 2026", 45, 15.0));

        activities.Add(
            new Swimming("05 Nov 2026", 40, 30));

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}
