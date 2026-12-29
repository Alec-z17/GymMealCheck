using GymMealCheck.Web.Models.Domain;

namespace GymMealCheck.Web.Repositories
{
    public interface IMealCheckRepository
    {
        IEnumerable<MealCheck> GetAll(Guid userId);
        MealCheck? Get(Guid id, Guid userId);
        MealCheck Add(MealCheck mealCheck);
    }
}