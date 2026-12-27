namespace OrderManagement
{
    public class OrderItem
    {
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int AvailableStock { get; set; }

        public decimal LineTotal => Price * Quantity;

        public bool HasValidDetails => Quantity > 0 && Price > 0;

        public bool HasSufficientStock => Quantity <= AvailableStock;

        public void ReduceStock()
        {
            AvailableStock -= Quantity;
        }
    }
}