using System.Collections.Generic;

namespace WeAreCarsRental
{
    public static class BookingManager
    {
        public static List<CarBooking> AllBookings { get; private set; } = new List<CarBooking>();

        public static void AddBooking(CarBooking booking)
        {
            AllBookings.Add(booking);
        }

        public static int GetTotalBookings()
        {
            return AllBookings.Count;
        }
    }
}