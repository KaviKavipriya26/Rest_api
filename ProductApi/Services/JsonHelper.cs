
using System.Text.Json;
using ProductApi.Models;

namespace ProductApi.Services;

public class JsonHelper
{
    // C# object to JSON string
    public string SerializeProduct(Product product)
    {
        string json = JsonSerializer.Serialize(product);

        return json;
    }

    // JSON string to C# object
    public Product? DeserializeProduct(string json)
    {
        Product? product =
            JsonSerializer.Deserialize<Product>(json);

        return product;
    }
}
