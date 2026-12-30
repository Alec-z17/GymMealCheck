using GymMealCheck.Web.Data;
using GymMealCheck.Web.Repositories;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using GymMealCheck.Web.Models.Domain;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<MealDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MealDbConnectionString")));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IImageRepository, CloudinaryImageRepository>();
builder.Services.AddScoped<IFeedbackRepository, CodexFeedbackRepository>();
builder.Services.AddScoped<IMealCheckRepository, MealCheckRepository>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.Events.OnRedirectToLogin = async context =>
        {
            if (context.Request.Path.StartsWithSegments("/api"))
            {
                // The API returns 401 with a clear message instead of the login page
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new
                {
                    title = "Unauthorized",
                    status = 401,
                    detail = "You are not signed in. Please sign in and try again."
                });
            }
            else
            {
                context.Response.Redirect(context.RedirectUri);
            }
        };
    });


var app = builder.Build();
// Create the test accounts the first time the app runs
using (var scope = app.Services.CreateScope())
{
    var userRepository = scope.ServiceProvider.GetRequiredService<IUserRepository>();
    var hasher = new PasswordHasher<AppUser>();

    foreach (var account in app.Configuration.GetSection("TestAccounts").GetChildren())
    {
        if (userRepository.Get(account.Key) == null)
        {
            var user = new AppUser { Username = account.Key };
            user.PasswordHash = hasher.HashPassword(user, account.Value!);
            userRepository.Add(user);
        }
    }
}


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");

    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
