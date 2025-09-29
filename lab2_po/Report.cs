using AutoServicePRO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab2_po
{
    internal class Report
    {
        public int Id { get; set; }
        public ReportType ReportType { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public string Data { get; set; }

        public void DisplayInfo()
        {
            Console.WriteLine($"Report: {ReportType} for period {PeriodStart:dd.MM.yyyy} - {PeriodEnd:dd.MM.yyyy}");
        }
    }
}
