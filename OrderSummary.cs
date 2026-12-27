namespace OrderManagement
{
    public class OrderSummary
    {
        public string OrderId { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Discount { get; set; }

        public decimal FinalAmount => Subtotal - Discount;
    }
}