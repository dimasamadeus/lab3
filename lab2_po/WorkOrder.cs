using AutoServicePRO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab2_po
{
    internal class WorkOrder
    {
        public int Id { get; set; }
        public DateTime CreationDate { get; set; }
        public Status Status { get; set; }
        public decimal TotalCost { get; set; }
        public Customer Customer { get; set; }
        public Car Car { get; set; }
        public List<OrderService> Services { get; set; } = new List<OrderService>();
        public List<OrderSparePart> SpareParts { get; set; } = new List<OrderSparePart>();

        public void DisplayInfo()
        {
            Console.WriteLine($"\nWork Order #{Id} from {CreationDate:dd.MM.yyyy}");
            Console.WriteLine($"Status: {Status}, Total cost: {TotalCost} rub.");
            Console.WriteLine("Services:");
            foreach (var service in Services)
            {
                service.DisplayInfo();
            }
            Console.WriteLine("Spare parts:");
            foreach (var part in SpareParts)
            {
                part.DisplayInfo();
            }
        }
    }
}
