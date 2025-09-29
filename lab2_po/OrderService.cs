using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab2_po
{
    internal class OrderService
    {
        public Service Service { get; set; }
        public int Quantity { get; set; }
        public decimal Cost { get; set; }

        public void DisplayInfo()
        {
            Console.WriteLine($"    {Service.Name} - {Quantity} pcs. x {Service.Price} rub. = {Cost} rub.");
        }
    }
}
