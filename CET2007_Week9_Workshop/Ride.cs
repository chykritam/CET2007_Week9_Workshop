using System;

namespace Exercise_1
{
    /// <summary>
    /// Represents a completed ride and calculates its fare.
    /// </summary>
    public class Ride
    {
        /// <summary>
        /// Gets or sets the distance travelled in kilometres.
        /// </summary>
        public double DistanceKm { get; set; }

        /// <summary>
        /// Gets or sets the base fare charged per kilometre (in GBP).
        /// </summary>
        public double BaseFarePerKm { get; set; }

        /// <summary>
        /// Gets or sets the fixed booking fee (in GBP).
        /// </summary>
        public double BookingFee { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the ride took place at night.
        /// </summary>
        public bool IsNightTime { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the passenger had luggage.
        /// </summary>
        public bool HasLuggage { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Ride"/> class with validated inputs.
        /// </summary>
        /// <param name="distanceKm">Distance in kilometres (must be greater than 0).</param>
        /// <param name="baseFarePerKm">Base fare per kilometre (must be greater than 0).</param>
        /// <param name="bookingFee">Booking fee (must be 0 or greater).</param>
        /// <param name="isNightTime">True if the ride occurred during night hours.</param>
        /// <param name="hasLuggage">True if the passenger brought luggage.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when distance or base fare is less than or equal to 0, or when booking fee is negative.
        /// </exception>
        public Ride(double distanceKm, double baseFarePerKm, double bookingFee, bool isNightTime, bool hasLuggage)
        {
            if (distanceKm <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(distanceKm), "Distance must be greater than 0.");
            }

            if (baseFarePerKm <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(baseFarePerKm), "Base fare per km must be greater than 0.");
            }

            if (bookingFee < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(bookingFee), "Booking fee cannot be negative.");
            }

            DistanceKm = distanceKm;
            BaseFarePerKm = baseFarePerKm;
            BookingFee = bookingFee;
            IsNightTime = isNightTime;
            HasLuggage = hasLuggage;
        }

        /// <summary>
        /// Calculates the total fare for this ride, applying night surcharge, luggage fee, and minimum fare rules.
        /// </summary>
        /// <returns>The final ride fare in GBP.</returns>
        public double CalculateFare()
        {
            double fare = DistanceKm * BaseFarePerKm + BookingFee;

            if (IsNightTime)
            {
                fare = fare * 1.2;
            }

            if (HasLuggage)
            {
                fare = fare + 2;
            }

            if (fare < 4)
            {
                fare = 4;
            }

            return fare;
        }

        /// <summary>
        /// Returns a formatted summary of the ride details and calculated fare.
        /// </summary>
        /// <returns>A string showing distance, base fare, luggage status, night status, and final fare.</returns>
        public override string ToString()
        {
            return $"Distance: {DistanceKm} km, Base Fare: £{BaseFarePerKm}, Luggage: {HasLuggage}, Night: {IsNightTime} => Fare: £{CalculateFare():F2}";
        }
    }
}
