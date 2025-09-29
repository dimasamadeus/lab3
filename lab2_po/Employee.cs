using AutoServicePRO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab2_po
{
    internal class Employee
    {
        public int Id { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public Position Position { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }

        public void DisplayInfo()
        {
            Console.WriteLine($"Employee: {LastName} {FirstName} - {Position}");
        }
    }
}
