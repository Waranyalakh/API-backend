namespace API
{
    public class SellTime
    {
        public int SellTimeID { get; set; }

        public int ItemID { get; set; }
        public Item? Item { get; set; }

        public TimeSpan Time { get; set; }
    }
}
