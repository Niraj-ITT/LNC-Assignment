using System;
using System.Linq;

namespace OrderManagement
{
    public class OrderService
    {
        private const string Border = "================================";

        private readonly IOrderHistory _orderHistory;
        private readonly IEmailSender _emailSender;

        public OrderService(IOrderHistory orderHistory, IEmailSender emailSender)
        {
            _orderHistory = orderHistory;
            _emailSender = emailSender;
        }

        public decimal ProcessOrder(Order order)
        {
            try
            {
                return PlaceOrder(order);
            }
            catch (OrderValidationException exception)
            {
                Console.WriteLine(exception.Message);
                return 0;
            }
        }

        public void ShowOrderHistory()
        {
            Console.WriteLine("ORDER HISTORY");

            foreach (var entry in _orderHistory.GetAll())
            {
                Console.WriteLine(entry);
            }
        }

        private decimal PlaceOrder(Order order)
        {
            PrintHeader();
            OrderValidator.Validate(order);
            Console.WriteLine($"{order.PaymentMethod} payment selected.");

            OrderReceipt receipt = CreateReceipt(order);
            ReceiptPrinter.Print(order, receipt);
            CompleteOrder(order, receipt);

            return receipt.FinalAmount;
        }

        private static void PrintHeader()
        {
            Console.WriteLine(Border);
            Console.WriteLine("       ORDER PROCESSING");
            Console.WriteLine(Border);
        }

        private static OrderReceipt CreateReceipt(Order order)
        {
            decimal subtotal = order.Items.Sum(item => item.LineTotal);

            return new OrderReceipt
            {
                OrderId = Guid.NewGuid().ToString(),
                Subtotal = subtotal,
                Discount = DiscountCalculator.Calculate(subtotal, order.DiscountCode)
            };
        }

        private void CompleteOrder(Order order, OrderReceipt receipt)
        {
            UpdateInventoryIfRequested(order);
            _orderHistory.Save(order, receipt);
            SendEmailIfRequested(order);
            PrintFooter();
        }

        private static void UpdateInventoryIfRequested(Order order)
        {
            if (order.UpdateInventory)
            {
                order.Items.ForEach(item => item.ReduceStock());
            }
        }

        private void SendEmailIfRequested(Order order)
        {
            if (order.SendEmail)
            {
                _emailSender.SendConfirmation(order.Email);
            }
        }

        private static void PrintFooter()
        {
            Console.WriteLine("Order processed successfully.");
            Console.WriteLine(Border);
        }
    }
}
