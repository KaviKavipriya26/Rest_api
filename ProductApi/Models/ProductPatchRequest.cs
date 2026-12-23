
using System.ComponentModel.DataAnnotations;

namespace ProductApi.Models;

public class ProductPatchRequest
{
    [StringLength(100, MinimumLength = 2)]
    public string? Name { get; set; }

    [Range(0.01, 10000000)]
    public decimal? Price { get; set; }
}
