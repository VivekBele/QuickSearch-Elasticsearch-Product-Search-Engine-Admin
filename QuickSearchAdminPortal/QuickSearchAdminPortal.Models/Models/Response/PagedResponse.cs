using System.Text.Json.Serialization;

namespace QuickSearchAdminPortal.Models
{
    public class PagedResponse<T>
    {
        [JsonPropertyName("items")]
        public IEnumerable<T> Items { get; set; } = new List<T>();

        [JsonPropertyName("total")]
        public long Total { get; set; }

        [JsonPropertyName("pageNumber")]
        public int PageNumber { get; set; }

        [JsonPropertyName("pageSize")]
        public int PageSize { get; set; }
    }
}
