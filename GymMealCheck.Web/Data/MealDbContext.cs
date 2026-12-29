using GymMealCheck.Web.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace GymMealCheck.Web.Data
{
    public class MealDbContext : DbContext
    {
        public MealDbContext(DbContextOptions<MealDbContext> options) : base(options)
        {
        }

        public DbSet<AppUser> AppUsers { get; set; }
        public DbSet<MealCheck> MealChecks { get; set; }
    }
}