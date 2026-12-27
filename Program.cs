using System;
using System.Collections.Generic;

namespace OrderManagement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var orderService = new OrderService(
                new FileOrderHistory("order-history.txt"),
                new ConsoleEmailSender());

            decimal total = orderService.ProcessOrder(CreateSampleOrder());

            Console.WriteLine("Returned Total: " + total);
            orderService.ShowOrderHistory();
            Console.ReadLine();
        }

        private static Order CreateSampleOrder()
        {
            return new Order
            {
                Items = CreateSampleItems(),
                CustomerName = "Rahul",
                Email = "rahul@example.com",
                Address = "Patna, Bihar",
                PaymentMethod = "UPI",
                DiscountCode = "SAVE10",
                SendEmail = true,
                UpdateInventory = true
            };
        }

        private static List<OrderItem> CreateSampleItems()
        {
            return new List<OrderItem>
            {
                new OrderItem { ProductName = "Laptop", Price = 50000, Quantity = 1, AvailableStock = 5 },
                new OrderItem { ProductName = "Mouse", Price = 1000, Quantity = 2, AvailableStock = 10 }
            };
        }
    }
}
