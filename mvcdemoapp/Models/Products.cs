using System.ComponentModel.DataAnnotations;

namespace mvcdemoapp.Models
{
    public class Products
    {
        public int ProductId { get; set; }
        [Required]
        public string? ProductName { get; set; }
        public string ProductDescription { get; set; } = string.Empty;
        public string ProductCategory { get; set; } = string.Empty;
        public decimal ProductPrice { get; set; }
        public bool IsAvailable { get; set; } = true;
    }
}