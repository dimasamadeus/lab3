using System;
using System.Collections.Generic;
using lab2_po;

namespace AutoServicePRO
{
    // Enums
    public enum Status { Accepted, InProgress, WaitingForParts, Completed }
    public enum Position { Manager, Mechanic, Administrator }
    public enum ReportType { ByRevenue, ByProfit, ByWorkVolume }


    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== AutoServicePRO System ===\n");

            // Create customer
            var customer = new Customer
            {
                Id = 1,
                LastName = "Ivanov",
                FirstName = "Petr",
                MiddleName = "Sergeevich",
                Phone = "+7-999-123-45-67",
                Email = "ivanov@mail.ru"
            };

            // Create car
            var car = new Car
            {
                Id = 1,
                VIN = "XW8AB123456789012",
                Brand = "Toyota",
                Model = "Camry",
                Year = 2018,
                Mileage = 75001,
                Customer = customer
            };

            customer.AddCar(car);

            // Create services
            var oilChange = new Service
            {
                Id = 1,
                Name = "Engine oil change",
                Description = "Oil and oil filter replacement",
                Price = 2500,
                Category = "Maintenance"
            };

            var diagnostics = new Service
            {
                Id = 2,
                Name = "Computer diagnostics",
                Description = "Vehicle electronic systems diagnostics",
                Price = 1500,
                Category = "Diagnostics"
            };

            // Create spare parts
            var oil = new SparePart
            {
                Id = 1,
                Name = "Engine oil 5W-30",
                Article = "OIL-123",
                Category = "Oils",
                PurchasePrice = 800,
                SalePrice = 1200,
                StockQuantity = 50,
                MinimumStock = 10
            };

            var filter = new SparePart
            {
                Id = 2,
                Name = "Oil filter",
                Article = "FIL-456",
                Category = "Filters",
                PurchasePrice = 300,
                SalePrice = 500,
                StockQuantity = 25,
                MinimumStock = 5
            };

            // Create order services
            var orderService1 = new OrderService
            {
                Service = oilChange,
                Quantity = 1,
                Cost = oilChange.Price
            };

            var orderService2 = new OrderService
            {
                Service = diagnostics,
                Quantity = 1,
                Cost = diagnostics.Price
            };

            // Create order spare parts
            var orderPart1 = new OrderSparePart
            {
                SparePart = oil,
                Quantity = 1,
                Cost = oil.SalePrice
            };

            var orderPart2 = new OrderSparePart
            {
                SparePart = filter,
                Quantity = 1,
                Cost = filter.SalePrice
            };

            // Create work order
            var workOrder = new WorkOrder
            {
                Id = 1,
                CreationDate = DateTime.Now,
                Status = Status.Completed,
                Customer = customer,
                Car = car,
                TotalCost = orderService1.Cost + orderService2.Cost + orderPart1.Cost + orderPart2.Cost
            };

            workOrder.Services.Add(orderService1);
            workOrder.Services.Add(orderService2);
            workOrder.SpareParts.Add(orderPart1);
            workOrder.SpareParts.Add(orderPart2);

            // Create employee
            var employee = new Employee
            {
                Id = 1,
                LastName = "Sidorov",
                FirstName = "Alexey",
                Position = Position.Manager,
                Login = "sidorov",
                Password = "password123"
            };

            // Display information
            customer.DisplayInfo();
            workOrder.DisplayInfo();
            employee.DisplayInfo();

            Console.WriteLine("\n=== Demo completed ===");
        }
    }
}