using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Address lectureAddress = new Address("500 University Avenue", "Rexburg", "ID", "USA");
        Lecture lecture = new Lecture(
            "The Future of Renewable Energy",
            "A look at new solar and wind technology and what it means for local communities.",
            "March 14, 2027",
            "7:00 PM",
            lectureAddress,
            "Dr. Elena Ramirez",
            150);

        Address receptionAddress = new Address("1200 Riverfront Drive", "St. Louis", "MO", "USA");
        Reception reception = new Reception(
            "Annual Community Awards Reception",
            "An evening of appetizers and music honoring local volunteers.",
            "April 22, 2027",
            "6:30 PM",
            receptionAddress,
            "rsvp@brightpathevents.com");

        Address outdoorAddress = new Address("45 Lakeview Park Road", "Boise", "ID", "USA");
        OutdoorGathering gathering = new OutdoorGathering(
            "Summer Kickoff Picnic",
            "Bring a blanket and join us for games, food trucks, and live music by the lake.",
            "June 5, 2027",
            "12:00 PM",
            outdoorAddress,
            "Sunny and 78 degrees F with a light breeze");

        List<Event> events = new List<Event> { lecture, reception, gathering };

        foreach (Event currentEvent in events)
        {
            Console.WriteLine("=== Standard Details ===");
            Console.WriteLine(currentEvent.GetStandardDetails());
            Console.WriteLine();

            Console.WriteLine("=== Full Details ===");
            Console.WriteLine(currentEvent.GetFullDetails());
            Console.WriteLine();

            Console.WriteLine("=== Short Description ===");
            Console.WriteLine(currentEvent.GetShortDescription());
            Console.WriteLine();
            Console.WriteLine("----------------------------------------");
            Console.WriteLine();
        }
    }
}
