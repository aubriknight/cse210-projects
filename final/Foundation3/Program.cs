using System;

class Program
{
    static void Main(string[] args)
    {
        Address lectureAddress = new Address(
            "500 University Ave",
            "Boise",
            "ID",
            "USA");

        Lecture lecture = new Lecture(
            "Technology Trends 2027",
            "A presentation about emerging technologies.",
            "March 15, 2027",
            "6:00 PM",
            lectureAddress,
            "Dr. Sarah Johnson",
            250);

        Address receptionAddress = new Address(
            "200 Grand Hotel",
            "Salt Lake City",
            "UT",
            "USA");

        Reception reception = new Reception(
            "Business Networking Night",
            "Meet local professionals and entrepreneurs.",
            "April 10, 2027",
            "7:00 PM",
            receptionAddress,
            "rsvp@networkingevent.com");

        Address outdoorAddress = new Address(
            "Green Valley Park",
            "Denver",
            "CO",
            "USA");

        OutdoorGathering outdoor = new OutdoorGathering(
            "Community Picnic",
            "Join us for food, games, and fun!",
            "May 20, 2027",
            "12:00 PM",
            outdoorAddress,
            "Sunny, 75°F");

        Console.WriteLine("LECTURE");
        Console.WriteLine("--------------------------------");
        Console.WriteLine(lecture.GetStandardDetails());
        Console.WriteLine();
        Console.WriteLine(lecture.GetFullDetails());
        Console.WriteLine();
        Console.WriteLine(lecture.GetShortDescription("Lecture"));

        Console.WriteLine("\n\nRECEPTION");
        Console.WriteLine("--------------------------------");
        Console.WriteLine(reception.GetStandardDetails());
        Console.WriteLine();
        Console.WriteLine(reception.GetFullDetails());
        Console.WriteLine();
        Console.WriteLine(reception.GetShortDescription("Reception"));

        Console.WriteLine("\n\nOUTDOOR GATHERING");
        Console.WriteLine("--------------------------------");
        Console.WriteLine(outdoor.GetStandardDetails());
        Console.WriteLine();
        Console.WriteLine(outdoor.GetFullDetails());
        Console.WriteLine();
        Console.WriteLine(outdoor.GetShortDescription("Outdoor Gathering"));
    }
}