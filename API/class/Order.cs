namespace API
{
    public class Order
    {
        public int OrderID { get; set; }

        public int UserID { get; set; }
        public User? User { get; set; }

        public int ItemID { get; set; }
        public Item? Item { get; set; }

        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
