using System;
using System.Collections.Generic;
using System.Linq;

namespace TravelCompany
{
    class Program
    {
        static void Main(string[] args)
        {
            List<TravelBooking> bookings = new List<TravelBooking>
            {
                new TravelBooking { CustomerName = "Ashreya", Destination = "ALaska", Price = 115000, DurationInDay = 7, IsInternational = true },
                new TravelBooking { CustomerName = "Sabah", Destination = "Inaruwa", Price = 1000, DurationInDay = 3, IsInternational = false },
                new TravelBooking { CustomerName = "PUnte", Destination = "Indonesia", Price = 112000, DurationInDay = 5, IsInternational = true },
                new TravelBooking { CustomerName = "ASSihs", Destination = "Tarahara", Price = 200, DurationInDay = 10, IsInternational = false },
                new TravelBooking { CustomerName = "Donald", Destination = "US", Price = 950000, DurationInDay = 6, IsInternational = true },
                new TravelBooking { CustomerName = "Trumph", Destination = "Usa", Price = 1800000, DurationInDay = 4, IsInternational = true }
            };

            // Filter bookings with Price > 10000 OR Duration > 4 days
            var filteredBookings = bookings
                .Where(b => b.Price > 10000 || b.DurationInDay > 4)
                .Select(b => new
                {
                    b.CustomerName,
                    b.Destination,
                    Category = b.IsInternational ? "International" : "Domestic",
                    b.Price
                })
                .OrderBy(b => b.Category)               // Domestic first (alphabetically Domestic < International)
                .ThenBy(b => b.Price);

            Console.WriteLine("Filtered and Sorted Tour Bookings:\n");

            foreach (var booking in filteredBookings)
            {
                Console.WriteLine($"Customer: {booking.CustomerName}");
                Console.WriteLine($"Destination: {booking.Destination}");
                Console.WriteLine($"Category: {booking.Category}");
                Console.WriteLine($"Price: Rs. {booking.Price}");
                Console.WriteLine(new string('-', 30));
            }
        }
    }
}
