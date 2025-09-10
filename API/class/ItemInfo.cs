using API;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class ItemInfo
{
    [Key]
    [ForeignKey("Item")]
    public int ItemID { get; set; }

    public string Overview { get; set; } = string.Empty;
    public string Benefit { get; set; } = string.Empty;
    public string Direction { get; set; } = string.Empty;
    public string Method { get; set; } = string.Empty;
    public string Storge { get; set; } = string.Empty;
    public string Caution { get; set; } = string.Empty;
    public string QA { get; set; } = string.Empty;

    public Item? Item { get; set; }
}
