using System;
using System.Collections.Generic;
using System.Text;

namespace Exercise_1
{
    /// <summary>
    /// Entry point for Exercise 1: Ride Fare System console application.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Creates sample rides, displays individual fares, and prints the daily summary.
        /// </summary>
        /// <param name="args">Command-line arguments.</param>
        public static void Main(string[] args)
        {
            // Ensures the £ symbol displays correctly in Windows Console
            Console.OutputEncoding = Encoding.UTF8;

            List<Ride> rides = new List<Ride>
            {
                new Ride(5, 1.2, 2.0, false, false),
                new Ride(8, 1.2, 2.0, true, true),
                new Ride(1.2, 1.2, 2.0, false, true)
            };

            Console.WriteLine("=== Ride Details and Fares ===");
            foreach (Ride ride in rides)
            {
                Console.WriteLine(ride);
            }

            RideStatistics stats = new RideStatistics();
            Console.WriteLine("\n=== Daily Summary ===");
            Console.WriteLine($"Total Earnings: £{stats.CalculateTotalEarnings(rides):F2}");
            Console.WriteLine($"Average Fare: £{stats.CalculateAverageFare(rides):F2}");
            Console.WriteLine($"Total Distance: {stats.CalculateTotalDistance(rides)} km");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
