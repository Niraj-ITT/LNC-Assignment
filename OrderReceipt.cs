namespace OrderManagement
{
    public class OrderReceipt
    {
        public string OrderId { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Discount { get; set; }
        public decimal FinalAmount => Subtotal - Discount;
    }
}
