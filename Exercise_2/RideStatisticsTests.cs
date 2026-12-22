using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Exercise_1; // References Ride and RideStatistics from Exercise_1

namespace Exercise_2
{
    /// <summary>
    /// Unit tests for the RideStatistics class summary and validation logic.
    /// </summary>
    [TestClass]
    public class RideStatisticsTests
    {
        private List<Ride> CreateSampleRides()
        {
            return new List<Ride>
            {
                new Ride(5, 1.2, 2.0, false, false),   // Fare: £8.00, Distance: 5
                new Ride(8, 1.2, 2.0, true, true),     // Fare: £15.92, Distance: 8
                new Ride(1.2, 1.2, 2.0, false, true)   // Fare: £5.44, Distance: 1.2
            };
        }

        /// <summary>
        /// Verifies that total earnings equals the sum of all individual ride fares.
        /// </summary>
        [TestMethod]
        public void CalculateTotalEarnings_ReturnsSumOfAllFares()
        {
            RideStatistics stats = new RideStatistics();
            List<Ride> rides = CreateSampleRides();

            double actual = stats.CalculateTotalEarnings(rides);

            Assert.AreEqual(29.36, actual, 0.001);
        }

        /// <summary>
        /// Verifies that average fare returns the correct mean across rides.
        /// </summary>
        [TestMethod]
        public void CalculateAverageFare_ReturnsCorrectAverage()
        {
            RideStatistics stats = new RideStatistics();
            List<Ride> rides = CreateSampleRides();

            double actual = stats.CalculateAverageFare(rides);

            Assert.AreEqual(29.36 / 3.0, actual, 0.001);
        }

        /// <summary>
        /// Verifies that total distance equals the sum of all ride distances.
        /// </summary>
        [TestMethod]
        public void CalculateTotalDistance_ReturnsSumOfDistances()
        {
            RideStatistics stats = new RideStatistics();
            List<Ride> rides = CreateSampleRides();

            double actual = stats.CalculateTotalDistance(rides);

            Assert.AreEqual(14.2, actual, 0.001);
        }

        /// <summary>
        /// Verifies that passing a null list throws ArgumentNullException for all methods.
        /// </summary>
        [TestMethod]
        public void CalculateTotalEarnings_NullList_ThrowsArgumentNullException()
        {
            RideStatistics stats = new RideStatistics();

            Assert.ThrowsException<ArgumentNullException>(() => stats.CalculateTotalEarnings(null));
            Assert.ThrowsException<ArgumentNullException>(() => stats.CalculateAverageFare(null));
            Assert.ThrowsException<ArgumentNullException>(() => stats.CalculateTotalDistance(null));
        }

        /// <summary>
        /// Verifies that passing an empty list throws ArgumentException for all methods.
        /// </summary>
        [TestMethod]
        public void CalculateTotalDistance_EmptyList_ThrowsArgumentException()
        {
            RideStatistics stats = new RideStatistics();
            List<Ride> emptyRides = new List<Ride>();

            Assert.ThrowsException<ArgumentException>(() => stats.CalculateTotalEarnings(emptyRides));
            Assert.ThrowsException<ArgumentException>(() => stats.CalculateAverageFare(emptyRides));
            Assert.ThrowsException<ArgumentException>(() => stats.CalculateTotalDistance(emptyRides));
        }
    }
}
