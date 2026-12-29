using GymMealCheck.Web.Data;
using GymMealCheck.Web.Models.Domain;

namespace GymMealCheck.Web.Repositories
{
    public class MealCheckRepository : IMealCheckRepository
    {
        private readonly MealDbContext mealDbContext;

        public MealCheckRepository(MealDbContext mealDbContext)
        {
            this.mealDbContext = mealDbContext;
        }

        public IEnumerable<MealCheck> GetAll(Guid userId)
        {
            return mealDbContext.MealChecks
                .Where(m => m.AppUserId == userId)
                .OrderByDescending(m => m.DateCreated)
                .ToList();
        }

        public MealCheck? Get(Guid id, Guid userId)
        {
            return mealDbContext.MealChecks
                .FirstOrDefault(m => m.Id == id && m.AppUserId == userId);
        }

        public MealCheck Add(MealCheck mealCheck)
        {
            mealDbContext.MealChecks.Add(mealCheck);
            mealDbContext.SaveChanges();
            return mealCheck;
        }
    }
}