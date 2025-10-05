using System.ComponentModel.DataAnnotations;

namespace RazorAuthDemo.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string Description { get; set; } = "";
        public string? ImageUrl { get; set; }
        // Foreign Key
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        // Navigation property
        public Category? Category { get; set; }

        public List<ProductFeature> Features { get; set; } = new();
    }
}
