using System.Text.Json.Serialization;

namespace QuickSearchAdminPortal.Models
{
    public class ProductResponse
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("price")]
        public decimal Price { get; set; }

        [JsonPropertyName("brand")]
        public string? Brand { get; set; }

        [JsonPropertyName("category")]
        public string? Category { get; set; }

        [JsonPropertyName("rating")]
        public decimal Rating { get; set; }

        [JsonPropertyName("created_at")]
        public DateTime Created_at { get; set; }

        [JsonPropertyName("imgURL")]
        public string? ImageURL { get; set; }
    }
}
