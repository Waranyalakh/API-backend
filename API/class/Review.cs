using System.ComponentModel.DataAnnotations;

namespace API
{
    public class Review
    {
        [Key]
        public int ReviewID { get; set; }

        public int ItemID { get; set; }
        public Item? Item { get; set; }

        public int UserID { get; set; }
        public User? User { get; set; }

        public string Comment { get; set; } 
        public DateTime DateTime { get; set; }
    }
}
