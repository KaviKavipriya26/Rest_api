
using System.ComponentModel.DataAnnotations;

namespace ProductApi.Models;

public class ProductRequest
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Category { get; set; } = string.Empty;

    [Range(0.01, 10000000)]
    public decimal Price { get; set; }

    [Required]
    [StringLength(20)]
    public string SKU { get; set; } = string.Empty;
}
