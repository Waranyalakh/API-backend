using Microsoft.EntityFrameworkCore;

namespace API.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }

        // ตารางทั้งหมด
        public DbSet<Item> Items { get; set; }
        public DbSet<ItemInfo> ItemInfos { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<SellTime> SellTimes { get; set; }

        
    }
}
