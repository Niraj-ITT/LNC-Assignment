using System;

namespace OrderManagement
{
    public static class ReceiptPrinter
    {
        private const string Divider = "--------------------------------";

        public static void Print(Order order, OrderReceipt receipt)
        {
            PrintCustomer(order);
            PrintItems(order);
            PrintTotals(receipt);
        }

        private static void PrintCustomer(Order order)
        {
            Console.WriteLine(Divider);
            Console.WriteLine("Customer: " + order.CustomerName);
            Console.WriteLine("Email: " + order.Email);
            Console.WriteLine("Address: " + order.Address);
            Console.WriteLine("Payment: " + order.PaymentMethod);
            Console.WriteLine(Divider);
        }

        private static void PrintItems(Order order)
        {
            foreach (var item in order.Items)
            {
                Console.WriteLine($"{item.ProductName} | {item.Quantity} | {item.Price} | {item.LineTotal}");
            }
        }

        private static void PrintTotals(OrderReceipt receipt)
        {
            Console.WriteLine(Divider);
            Console.WriteLine("Subtotal: " + receipt.Subtotal);
            Console.WriteLine("Discount: " + receipt.Discount);
            Console.WriteLine("Final Amount: " + receipt.FinalAmount);
            Console.WriteLine("Order ID: " + receipt.OrderId);
        }
    }
}
