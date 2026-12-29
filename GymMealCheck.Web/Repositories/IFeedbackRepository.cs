using GymMealCheck.Web.Models.ViewModels;

namespace GymMealCheck.Web.Repositories
{
    public interface IFeedbackRepository
    {
        MealFeedback? Analyse(IFormFile file);
    }
}