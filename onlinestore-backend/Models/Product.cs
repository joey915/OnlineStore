using System.Text.Json.Serialization;

namespace OnlineStoreAPI.Models
{
    public class Product
    {
        [JsonPropertyName("productID")]
        public int Id { get; set; }

        [JsonPropertyName("productName")]
        public string Name { get; set; }

        [JsonPropertyName("price")]
        public decimal Price { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("stock")]
        public int Stock { get; set; }
    }
}
