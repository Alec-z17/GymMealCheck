using System.Security.Claims;
using GymMealCheck.Web.Models.Domain;
using GymMealCheck.Web.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymMealCheck.Web.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AnalyseController : ControllerBase
    {
        private const long MaxFileSize = 10 * 1024 * 1024; // 10 MB max as imported from my iPhone photos.

        private readonly IImageRepository imageRepository;
        private readonly IFeedbackRepository feedbackRepository;
        private readonly IMealCheckRepository mealCheckRepository;

        public AnalyseController(IImageRepository imageRepository,
            IFeedbackRepository feedbackRepository,
            IMealCheckRepository mealCheckRepository)
        {
            this.imageRepository = imageRepository;
            this.feedbackRepository = feedbackRepository;
            this.mealCheckRepository = mealCheckRepository;
        }

        [HttpPost]
        public IActionResult Analyse(IFormFile? image)
        {
            // 1. Validate before calling any outside service
            if (image == null || image.Length == 0)
            {
                return Problem("No image was sent. Please choose a photo of your meal.", null, 400);
            }

            if (image.Length > MaxFileSize)
            {
                return Problem("The image is too large. The maximum size is 10 MB.", null, 400);
            }

            if (!IsJpegOrPng(image))
            {
                return Problem("Unsupported file type. Please upload a JPG or PNG image.", null, 400);
            }

            // 2. Ask the AI for feedback
            var feedback = feedbackRepository.Analyse(image);
            if (feedback == null)
            {
                return Problem("The AI feedback service (Codex CLI) is unavailable. Please try again later.", null, 503);
            }

            // 3. Store the original photo once in Cloudinary
            var publicId = imageRepository.Upload(image);
            if (publicId == null)
            {
                return Problem("The image storage service (Cloudinary) is unavailable. Please try again later.", null, 503);
            }

            // 4. Save the result for the signed-in user
            var mealCheck = new MealCheck
            {
                DateCreated = DateTime.Now,
                ImagePublicId = publicId,
                MealName = feedback.MealName,
                BalanceScore = feedback.BalanceScore,
                Feedback = feedback.Feedback,
                AppUserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!)
            };

            mealCheckRepository.Add(mealCheck);

            // 5. Send the feedback back
            return Ok(new
            {
                id = mealCheck.Id,
                mealName = mealCheck.MealName,
                balanceScore = mealCheck.BalanceScore,
                feedback = mealCheck.Feedback,
                dateCreated = mealCheck.DateCreated,
                imageUrl = imageRepository.GetLargeUrl(publicId)
            });
        }

        private static bool IsJpegOrPng(IFormFile image)
        {
            // Look at the first bytes too, because a file can be renamed to .jpg
            var header = new byte[8];
            using var stream = image.OpenReadStream();
            var read = stream.ReadAtLeast(header, header.Length, false);

            var jpeg = new byte[] { 0xFF, 0xD8, 0xFF };
            var png = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };

            if (image.ContentType == "image/jpeg")
            {
                return read >= 3 && header.Take(3).SequenceEqual(jpeg);
            }

            if (image.ContentType == "image/png")
            {
                return read == 8 && header.SequenceEqual(png);
            }

            return false;
        }
    }
}