using System.Security.Claims;
using GymMealCheck.Web.Models.Domain;
using GymMealCheck.Web.Models.ViewModels;
using GymMealCheck.Web.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymMealCheck.Web.Controllers
{
    [Authorize]
    public class MealsController : Controller
    {
        private readonly IMealCheckRepository mealCheckRepository;
        private readonly IImageRepository imageRepository;

        public MealsController(IMealCheckRepository mealCheckRepository, IImageRepository imageRepository)
        {
            this.mealCheckRepository = mealCheckRepository;
            this.imageRepository = imageRepository;
        }

        // The page where you upload a photo
        [HttpGet]
        public IActionResult Check()
        {
            return View();
        }

        // All meals of the signed-in user, with small thumbnails
        [HttpGet]
        public IActionResult History()
        {
            var meals = mealCheckRepository.GetAll(GetUserId())
                .Select(m => ToViewModel(m, imageRepository.GetThumbnailUrl(m.ImagePublicId)))
                .ToList();

            return View(meals);
        }

        // One meal, only if it belongs to the signed-in user
        [HttpGet]
        public IActionResult Result(Guid id)
        {
            var meal = mealCheckRepository.Get(id, GetUserId());

            if (meal == null)
            {
                return NotFound();
            }

            return View(ToViewModel(meal, imageRepository.GetLargeUrl(meal.ImagePublicId)));
        }

        private Guid GetUserId()
        {
            return Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        private static MealCheckViewModel ToViewModel(MealCheck meal, string imageUrl)
        {
            return new MealCheckViewModel
            {
                Id = meal.Id,
                DateCreated = meal.DateCreated,
                MealName = meal.MealName,
                BalanceScore = meal.BalanceScore,
                Feedback = meal.Feedback,
                ImageUrl = imageUrl
            };
        }
    }
}