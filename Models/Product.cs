using System.ComponentModel.DataAnnotations;

namespace DemoProjectApp.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        // Foreign key for the relationship
        public int CategoryId { get; set; }

        // Navigation property for the relationship
        public Category Category { get; set; }
    }
}
