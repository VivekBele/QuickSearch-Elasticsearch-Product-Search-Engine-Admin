using System.Net;
using System.Net.Http.Json;
using QuickSearchAdminPortal.Models;

namespace QuickSearchAdminPortal.ApiClient
{
    public class QuickSearchApiClient : IQuickSearchApiClient
    {
        private readonly HttpClient _httpClient;

        public QuickSearchApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<LoginResponse> LoginAsync(string username, string password)
        {
            try
            {
                var request = new LoginRequest { Username = username, Password = password };
                var response = await _httpClient.PostAsJsonAsync("api/auth/login", request);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
                    return result ?? new LoginResponse { Success = false, Message = "Failed to parse response." };
                }
                else if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
                    return result ?? new LoginResponse { Success = false, Message = "Invalid credentials." };
                }

                return new LoginResponse { Success = false, Message = $"Login failed with status: {response.StatusCode}" };
            }
            catch (Exception ex)
            {
                return new LoginResponse { Success = false, Message = $"An error occurred: {ex.Message}" };
            }
        }

        public async Task<PagedResponse<ProductResponse>?> GetProductsAsync(
            int pageNumber, 
            int pageSize, 
            string? term = null, 
            string? category = null, 
            string? brand = null, 
            string? sortField = null, 
            string? sortOrder = null)
        {
            try
            {
                // We fetch from database for the admin portal, so isFromElastic=false
                var url = $"api/products/all?pageNumber={pageNumber}&pageSize={pageSize}&isFromElastic=false";
                
                if (!string.IsNullOrWhiteSpace(term))
                    url += $"&term={Uri.EscapeDataString(term)}";
                if (!string.IsNullOrWhiteSpace(category))
                    url += $"&category={Uri.EscapeDataString(category)}";
                if (!string.IsNullOrWhiteSpace(brand))
                    url += $"&brand={Uri.EscapeDataString(brand)}";
                if (!string.IsNullOrWhiteSpace(sortField))
                    url += $"&sortField={Uri.EscapeDataString(sortField)}";
                if (!string.IsNullOrWhiteSpace(sortOrder))
                    url += $"&sortOrder={Uri.EscapeDataString(sortOrder)}";

                var response = await _httpClient.GetAsync(url);
                if (response.StatusCode == HttpStatusCode.NoContent)
                {
                    return new PagedResponse<ProductResponse>
                    {
                        Items = Array.Empty<ProductResponse>(),
                        Total = 0,
                        PageNumber = pageNumber,
                        PageSize = pageSize
                    };
                }

                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<PagedResponse<ProductResponse>>();
            }
            catch
            {
                return null;
            }
        }

        public async Task<ProductResponse?> GetProductByIdAsync(int productId)
        {
            try
            {
                // We fetch from database, so isFromElastic=false
                var response = await _httpClient.GetAsync($"api/products/{productId}?isFromElastic=false");
                if (response.StatusCode == HttpStatusCode.NoContent)
                    return null;

                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<ProductResponse>();
            }
            catch
            {
                return null;
            }
        }

        public async Task<bool> UpdateProductAsync(int productId, ProductResponse product)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"api/products/{productId}", product);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteProductAsync(int productId)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"api/products/{productId}");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<IEnumerable<UserResponse>> GetUsersAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/users");
                response.EnsureSuccessStatusCode();
                var users = await response.Content.ReadFromJsonAsync<IEnumerable<UserResponse>>();
                return users ?? Array.Empty<UserResponse>();
            }
            catch
            {
                return Array.Empty<UserResponse>();
            }
        }

        public async Task<bool> DeleteUserAsync(int userId)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"api/users/{userId}");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }
}
