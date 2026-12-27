using System.Collections.Generic;

namespace OrderManagement
{
    public static class OrderValidator
    {
        private static readonly HashSet<string> PaymentMethods = new() { "Cash", "Card", "UPI" };

        public static void Validate(Order order)
        {
            ValidateHasItems(order.Items);
            ValidateRequired(order.CustomerName, "Customer name is required.");
            ValidateRequired(order.Email, "Email is required.");
            ValidateRequired(order.Address, "Address is required.");
            ValidatePaymentMethod(order.PaymentMethod);
            order.Items.ForEach(ValidateItem);
        }

        private static void ValidateHasItems(List<OrderItem> items)
        {
            if (items == null || items.Count == 0)
            {
                throw new OrderValidationException("Order items cannot be empty.");
            }
        }

        private static void ValidateRequired(string value, string errorMessage)
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new OrderValidationException(errorMessage);
            }
        }

        private static void ValidatePaymentMethod(string paymentMethod)
        {
            if (!PaymentMethods.Contains(paymentMethod))
            {
                throw new OrderValidationException("Invalid payment method.");
            }
        }

        private static void ValidateItem(OrderItem item)
        {
            if (item.Quantity <= 0 || item.Price <= 0)
            {
                throw new OrderValidationException("Invalid product details.");
            }

            if (item.Quantity > item.AvailableStock)
            {
                throw new OrderValidationException($"Insufficient stock for {item.ProductName}");
            }
        }
    }
}
