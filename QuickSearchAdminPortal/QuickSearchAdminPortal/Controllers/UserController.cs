using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuickSearchAdminPortal.ApiClient;

namespace QuickSearchAdminPortal.Controllers
{
    [Authorize]
    public class UserController : Controller
    {
        private readonly IQuickSearchApiClient _apiClient;

        public UserController(IQuickSearchApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _apiClient.GetUsersAsync();
            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _apiClient.DeleteUserAsync(id);
            if (success)
            {
                TempData["SuccessMessage"] = $"User #{id} deleted successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = $"Failed to delete user #{id}. Please try again.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
