using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Exercise_1; // References Ride from Exercise_1

namespace Exercise_2
{
    /// <summary>
    /// Unit tests for the Ride class fare calculation and validation logic.
    /// </summary>
    [TestClass]
    public class RideTests
    {
        /// <summary>
        /// Verifies fare calculation for a standard daytime ride without luggage.
        /// </summary>
        [TestMethod]
        public void CalculateFare_Daytime_NoLuggage_ReturnsExpectedFare()
        {
            // Arrange: 5 km * £1 + £2 booking = £7.00
            Ride ride = new Ride(5, 1.0, 2.0, false, false);

            // Act
            double actual = ride.CalculateFare();

            // Assert
            Assert.AreEqual(7.0, actual, 0.001);
        }

        /// <summary>
        /// Verifies that the 20% night surcharge is applied correctly.
        /// </summary>
        [TestMethod]
        public void CalculateFare_NightTime_AppliesNightSurcharge()
        {
            // Arrange: (5 * £1 + £2) * 1.2 = £8.40
            Ride ride = new Ride(5, 1.0, 2.0, true, false);

            // Act
            double actual = ride.CalculateFare();

            // Assert
            Assert.AreEqual(8.4, actual, 0.001);
        }

        /// <summary>
        /// Verifies that having luggage adds the fixed £2 fee.
        /// </summary>
        [TestMethod]
        public void CalculateFare_WithLuggage_AddsLuggageFee()
        {
            // Arrange: (5 * £1 + £2) + £2 luggage = £9.00
            Ride ride = new Ride(5, 1.0, 2.0, false, true);

            // Act
            double actual = ride.CalculateFare();

            // Assert
            Assert.AreEqual(9.0, actual, 0.001);
        }

        /// <summary>
        /// Verifies that very short rides enforce the £4 minimum fare.
        /// </summary>
        [TestMethod]
        public void CalculateFare_VeryShortRide_UsesMinimumFare()
        {
            // Arrange: 0.5 * £1 + £1 = £1.50, enforced minimum is £4.00
            Ride ride = new Ride(0.5, 1.0, 1.0, false, false);

            // Act
            double actual = ride.CalculateFare();

            // Assert
            Assert.AreEqual(4.0, actual, 0.001);
        }

        /// <summary>
        /// Verifies that zero or negative distances throw ArgumentOutOfRangeException.
        /// </summary>
        [TestMethod]
        public void Constructor_InvalidDistance_ThrowsArgumentOutOfRange()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Ride(0, 1.0, 2.0, false, false));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Ride(-5, 1.0, 2.0, false, false));
        }

        /// <summary>
        /// Verifies that zero or negative base fares throw ArgumentOutOfRangeException.
        /// </summary>
        [TestMethod]
        public void Constructor_InvalidBaseFare_ThrowsArgumentOutOfRange()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Ride(5, 0, 2.0, false, false));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Ride(5, -1.5, 2.0, false, false));
        }

        /// <summary>
        /// Verifies that negative booking fees throw ArgumentOutOfRangeException.
        /// </summary>
        [TestMethod]
        public void Constructor_NegativeBookingFee_ThrowsArgumentOutOfRange()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Ride(5, 1.0, -1.0, false, false));
        }
    }
}
