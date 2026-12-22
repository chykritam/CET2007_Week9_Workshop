using System;
using System.Collections.Generic;

namespace Exercise_1
{
    /// <summary>
    /// Provides summary calculations for a collection of completed rides.
    /// </summary>
    public class RideStatistics
    {
        /// <summary>
        /// Calculates the total earnings across all rides in the list.
        /// </summary>
        /// <param name="rides">The list of completed rides.</param>
        /// <returns>The sum of all ride fares in GBP.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="rides"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown when <paramref name="rides"/> is empty.</exception>
        public double CalculateTotalEarnings(List<Ride> rides)
        {
            ValidateRides(rides);

            double total = 0;
            foreach (Ride ride in rides)
            {
                total += ride.CalculateFare();
            }
            return total;
        }

        /// <summary>
        /// Calculates the average fare across all rides in the list.
        /// </summary>
        /// <param name="rides">The list of completed rides.</param>
        /// <returns>The average ride fare in GBP.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="rides"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown when <paramref name="rides"/> is empty.</exception>
        public double CalculateAverageFare(List<Ride> rides)
        {
            ValidateRides(rides);

            return CalculateTotalEarnings(rides) / rides.Count;
        }

        /// <summary>
        /// Calculates the total distance driven across all rides in the list.
        /// </summary>
        /// <param name="rides">The list of completed rides.</param>
        /// <returns>The sum of distances in kilometres.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="rides"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown when <paramref name="rides"/> is empty.</exception>
        public double CalculateTotalDistance(List<Ride> rides)
        {
            ValidateRides(rides);

            double totalDistance = 0;
            foreach (Ride ride in rides)
            {
                totalDistance += ride.DistanceKm;
            }
            return totalDistance;
        }

        private void ValidateRides(List<Ride> rides)
        {
            if (rides == null)
            {
                throw new ArgumentNullException(nameof(rides), "Rides list cannot be null.");
            }

            if (rides.Count == 0)
            {
                throw new ArgumentException("Rides list cannot be empty.", nameof(rides));
            }
        }
    }
}
