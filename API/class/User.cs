namespace API
{
    public class User
    {
        public int UserID { get; set; }
        public string Name { get; set; } = string.Empty;

        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();


    }
}
