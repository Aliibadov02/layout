using System.ComponentModel.DataAnnotations;

namespace layout.Models;

public class Product
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string Name { get; set; } = "";

    [Range(0.01, 999999)]
    public decimal Price { get; set; }

    [StringLength(200)]
    public string? Description { get; set; }
}
