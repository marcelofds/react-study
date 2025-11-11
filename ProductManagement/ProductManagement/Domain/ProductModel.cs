using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Domain;

public class ProductModel
{
    
    public int Id { get; set; }
    
    [Required]
    public string Name { get; set; } //Name (string, required, max length 100)

    public string? Description { get; set; } //Description (string, optional)

    public decimal Price { get; set; } // Price (decimal, must be >= 0)

    public DateTime CreatedDate { get; set; } =
        DateTime.UtcNow;  //CreatedDate (DateTime, set automatically when product is created)
}