using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuickSearchAdminPortal.ApiClient;
using QuickSearchAdminPortal.Models;

namespace QuickSearchAdminPortal.Controllers
{
    [Authorize]
    public class ProductController : Controller
    {
        private readonly IQuickSearchApiClient _apiClient;

        public ProductController(IQuickSearchApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<IActionResult> Index(
            int pageNumber = 1, 
            int pageSize = 10, 
            string? term = null, 
            string? category = null, 
            string? brand = null, 
            string? sortField = null, 
            string? sortOrder = null)
        {
            ViewBag.CurrentPage = pageNumber;
            ViewBag.PageSize = pageSize;
            ViewBag.Term = term;
            ViewBag.Category = category;
            ViewBag.Brand = brand;
            ViewBag.SortField = sortField;
            ViewBag.SortOrder = sortOrder;

            var response = await _apiClient.GetProductsAsync(pageNumber, pageSize, term, category, brand, sortField, sortOrder);
            if (response == null)
            {
                ViewBag.ErrorMessage = "Failed to load products from the API.";
                return View(new PagedResponse<ProductResponse>());
            }

            return View(response);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _apiClient.GetProductByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductResponse product)
        {
            if (id != product.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(product);
            }

            var success = await _apiClient.UpdateProductAsync(id, product);
            if (success)
            {
                TempData["SuccessMessage"] = "Product updated successfully.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "An error occurred while updating the product. Please try again.");
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _apiClient.DeleteProductAsync(id);
            if (success)
            {
                TempData["SuccessMessage"] = $"Product #{id} deleted successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = $"Failed to delete product #{id}. Please try again.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
