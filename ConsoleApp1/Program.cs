using System;
using System.Globalization;
using ConsoleApp1.Entities;
using ConsoleApp1.Services;



namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Coloque a data que deseja alugar o carro!");
            Console.Write("Modelo do carro: ");
            String model = Console.ReadLine();
            Console.Write("Qual é a data de retirada? (dd/MM/yyyy HH:mm): ");
            DateTime start = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            Console.Write("Qual é a data de devolução? (dd/MM/yyyy HH:mm): ");
            DateTime finish = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);

            Console.Write("Entre com o preço por hora: ");
            double hour = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.Write("Entre com o preço por dia: ");
            double day = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            CarRental carRental = new CarRental(start, finish, new Vehicle(model));

            RentalService rentalService = new RentalService(day, hour, new BrazilTaxService());

            rentalService.ProcessInvoice(carRental);

            Console.WriteLine("FATURA:");
            Console.WriteLine(carRental.Invoice);


        }
    }
}
