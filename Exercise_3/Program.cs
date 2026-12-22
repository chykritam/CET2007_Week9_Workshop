using System;
using System.Text;
using Exercise_1; // References Ride from Exercise_1

namespace Exercise_3
{
    /// <summary>
    /// Entry point for Exercise 3: Debugging verification runner for the luggage fee calculation.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Runs the luggage-fee test case and prints a summary of the debugging findings.
        /// </summary>
        /// <param name="args">Command-line arguments.</param>
        public static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("=== Exercise 3: Luggage Fee Debug Verification ===");

            // Set a breakpoint on the line below or inside Exercise_1.Ride.CalculateFare()
            Ride luggageRide = new Ride(5, 1.0, 2.0, false, true);
            double calculatedFare = luggageRide.CalculateFare();

            Console.WriteLine($"Ride: {luggageRide}");
            Console.WriteLine($"Expected Fare: £9.00 | Actual Fare: £{calculatedFare:F2}");
            Console.WriteLine(Math.Abs(calculatedFare - 9.0) < 0.001
                ? "Status: PASS - Luggage fee bug is fixed."
                : "Status: FAIL - Check luggage fee logic in Exercise_1/Ride.cs.");

            Console.WriteLine("\nDebugging Notes:");
            Console.WriteLine("- Bug introduced: fare = fare - 2 instead of fare = fare + 2.");
            Console.WriteLine("- Using a breakpoint in CalculateFare(), Locals, Watch 1, and Step Over (F10)");
            Console.WriteLine("  showed fare decreasing from £7 to £5 instead of increasing to £9.");
            Console.WriteLine("- Fixed back to fare = fare + 2; all 12 unit tests in Exercise_2 pass.");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
