using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Address lectureAddress = new Address("500 University Avenue", "Rexburg", "ID", "USA");
        Lecture lecture = new Lecture(
            lectureAddress
            150);

        Address receptionAddress = new Address("1200 Riverfront Drive", "St. Louis", "MO", "USA");
        Reception reception = new Reception(
            receptionAddress);

        Address outdoorAddress = new Address("45 Lakeview Park Road", "Boise", "ID", "USA");
        OutdoorGathering gathering = new OutdoorGathering(
            outdoorAddress
            );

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
