// Models/Category.cs
using DemoProjectApp.Models;
using System.ComponentModel.DataAnnotations;

public class Category
{
    [Key]
    public int CategoryId { get; set; }
    public string Name { get; set; }

    // Navigation property for the relationship
    public ICollection<Product> Products { get; set; }
}