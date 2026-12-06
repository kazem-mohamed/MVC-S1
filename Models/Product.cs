using System.ComponentModel.DataAnnotations;

namespace MVC_S1.Models;

public class Product
{
    public int Id { get; set; }

    [Required, StringLength(80, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(40)]
    public string Category { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "100000", ErrorMessage = "Price must be greater than zero.")]
    public decimal Price { get; set; }
}
