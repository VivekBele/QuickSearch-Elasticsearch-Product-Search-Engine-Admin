using QuickSearchAdminPortal.Models;

namespace QuickSearchAdminPortal.ApiClient
{
    public interface IQuickSearchApiClient
    {
        Task<LoginResponse> LoginAsync(string username, string password);
        Task<PagedResponse<ProductResponse>?> GetProductsAsync(int pageNumber, int pageSize, string? term = null, string? category = null, string? brand = null, string? sortField = null, string? sortOrder = null);
        Task<ProductResponse?> GetProductByIdAsync(int productId);
        Task<bool> UpdateProductAsync(int productId, ProductResponse product);
        Task<bool> DeleteProductAsync(int productId);
        Task<IEnumerable<UserResponse>> GetUsersAsync();
        Task<bool> DeleteUserAsync(int userId);
    }
}
