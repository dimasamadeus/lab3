using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab2_po
{
    internal class Service
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }

        public void DisplayInfo()
        {
            Console.WriteLine($"  Service: {Name} - {Price} rub.");
        }
    }
}
