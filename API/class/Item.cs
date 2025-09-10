
namespace API
{
    public class Item
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Img { get; set; }
        public decimal Price { get; set; }
        public int Size { get; set; }

        public ItemInfo? Info { get; set; }
        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<SellTime> SellTimes { get; set; } = new List<SellTime>();
    }
}
