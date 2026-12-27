using System.Collections.Generic;

namespace OrderManagement
{
    public static class DiscountCalculator
    {
        private static readonly Dictionary<string, decimal> DiscountRates = new()
        {
            { "SAVE10", 0.10m },
            { "SAVE20", 0.20m },
            { "WELCOME", 0.05m }
        };

        public static decimal Calculate(decimal subtotal, string discountCode)
        {
            if (discountCode != null && DiscountRates.TryGetValue(discountCode, out decimal rate))
            {
                return subtotal * rate;
            }

            return 0;
        }
    }
}
