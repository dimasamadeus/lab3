using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab2_po
{
    internal class OrderSparePart
    {
        public SparePart SparePart { get; set; }
        public int Quantity { get; set; }
        public decimal Cost { get; set; }

        public void DisplayInfo()
        {
            Console.WriteLine($"    {SparePart.Name} - {Quantity} pcs. x {SparePart.SalePrice} rub. = {Cost} rub.");
        }
    }
}
