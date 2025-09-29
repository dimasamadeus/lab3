using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoServicePRO;

namespace lab2_po
{
    internal class Customer
    {
        public int Id { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public List<Car> Cars { get; set; } = new List<Car>();

        public void AddCar(Car car)
        {
            Cars.Add(car);
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Customer: {LastName} {FirstName} {MiddleName}");
            Console.WriteLine($"Phone: {Phone}, Email: {Email}");
            Console.WriteLine("Cars:");
            foreach (var car in Cars)
            {
                car.DisplayInfo();
            }
        }
    }
}
