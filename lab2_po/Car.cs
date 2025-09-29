using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoServicePRO;

namespace lab2_po
{
    internal class Car
    {
        public int Id { get; set; }
        public string VIN { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public int Mileage { get; set; }
        public Customer Customer { get; set; }
        public List<WorkOrder> Orders { get; set; } = new List<WorkOrder>();

        public void DisplayInfo()
        {
            Console.WriteLine($"  {Brand} {Model} ({Year}), VIN: {VIN}, Mileage: {Mileage} km");
        }
    }
}
