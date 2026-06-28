using Microsoft.AspNetCore.Authentication.Cookies;
using QuickSearchAdminPortal.ApiClient;

namespace QuickSearchAdminPortal
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // Configure Cookie Authentication
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Account/Login";
                    options.LogoutPath = "/Account/Logout";
                    options.ExpireTimeSpan = TimeSpan.FromHours(2);
                });

            // Register Typed HttpClient for ApiClient
            builder.Services.AddHttpClient<IQuickSearchApiClient, QuickSearchApiClient>(client =>
            {
                var apiServiceUrl = builder.Configuration["ApiServiceUrl"] ?? "http://localhost:5094/";
                client.BaseAddress = new Uri(apiServiceUrl);
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            if (!app.Environment.IsDevelopment())
            {
                app.UseHttpsRedirection();
            }
            app.UseRouting();

            app.UseAuthentication(); // MUST be before UseAuthorization
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Product}/{action=Index}/{id?}") // Default route is now Product list!
                .WithStaticAssets();

            app.Run();
        }
    }
}
