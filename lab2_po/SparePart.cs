using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab2_po
{
    internal class SparePart
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Article { get; set; }
        public string Category { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal SalePrice { get; set; }
        public int StockQuantity { get; set; }
        public int MinimumStock { get; set; }

        public void DisplayInfo()
        {
            Console.WriteLine($"  Spare part: {Name} (Art: {Article}) - {SalePrice} rub. (Stock: {StockQuantity})");
        }
    }
}
