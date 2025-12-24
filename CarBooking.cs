using System;

namespace WeAreCarsRental
{
    public class CarBooking
    {
        public string CustomerFirstName { get; set; }
        public string CustomerSurname { get; set; }
        public string CustomerAddress { get; set; }
        public int CustomerAge { get; set; }
        public bool HasValidLicense { get; set; }
        public int NumberOfDays { get; set; }
        public string CarType { get; set; }
        public string FuelType { get; set; }
        public bool UnlimitedMileage { get; set; }
        public bool BreakdownCover { get; set; }
        public DateTime BookingDate { get; set; }
        public decimal TotalPrice { get; set; }

        public CarBooking()
        {
            BookingDate = DateTime.Now;
        }

        public decimal CalculateTotalPrice()
        {
            decimal basePrice = NumberOfDays * 25m; // £25 per day
            decimal carTypeCost = 0m;
            decimal fuelTypeCost = 0m;
            decimal extrasCost = 0m;

            // Car type costs
            switch (CarType)
            {
                case "City car":
                    carTypeCost = 0m;
                    break;
                case "Family car":
                    carTypeCost = 50m;
                    break;
                case "Sports car":
                    carTypeCost = 75m;
                    break;
                case "SUV":
                    carTypeCost = 65m;
                    break;
            }

            // Fuel type costs
            switch (FuelType)
            {
                case "Petrol":
                case "Diesel":
                    fuelTypeCost = 0m;
                    break;
                case "Hybrid":
                    fuelTypeCost = 30m;
                    break;
                case "Full electric":
                    fuelTypeCost = 50m;
                    break;
            }

            // Optional extras
            if (UnlimitedMileage)
                extrasCost += NumberOfDays * 10m;

            if (BreakdownCover)
                extrasCost += NumberOfDays * 2m;

            TotalPrice = basePrice + carTypeCost + fuelTypeCost + extrasCost;
            return TotalPrice;
        }
    }
}