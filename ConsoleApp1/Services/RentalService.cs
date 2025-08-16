using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp1.Entities;
namespace ConsoleApp1.Services
{
    internal class RentalService
    {
        public double PricePerDay { get; private set; }
        public double PricePerHour { get; private set; }
        private ITaxService _taxService;
        public RentalService(double pricePerDay, double pricePerHour, ITaxService taxService )
        {
            PricePerDay = pricePerDay;
            PricePerHour = pricePerHour;
            _taxService = taxService;
        }
        public void ProcessInvoice(CarRental carRental)     
        {
            TimeSpan duration = carRental.Finish.Subtract(carRental.Start);
            double basicPayment = 0.0;
            if (duration.TotalHours <= 12.0)
            {
                basicPayment = PricePerHour * Math.Ceiling(duration.TotalHours);
            }
            else
            {
                basicPayment = PricePerDay * Math.Ceiling(duration.TotalDays);
            }
            double tax = _taxService.Tax(basicPayment);
            carRental.Invoice = new Invoice(basicPayment, tax);
        }   
    }
}
