using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace GymMealCheck.Web.Repositories
{
    public class CloudinaryImageRepository : IImageRepository
    {
        private readonly Cloudinary client;

        public CloudinaryImageRepository(IConfiguration configuration)
        {
            var account = new Account(
                configuration.GetSection("Cloudinary")["CloudName"],
                configuration.GetSection("Cloudinary")["ApiKey"],
                configuration.GetSection("Cloudinary")["ApiSecret"]);

            client = new Cloudinary(account);
        }

        public string? Upload(IFormFile file)
        {
            try
            {
                using var stream = file.OpenReadStream();
                var uploadParams = new ImageUploadParams()
                {
                    File = new FileDescription(file.FileName, stream),
                    DisplayName = file.FileName
                };

                var uploadResult = client.Upload(uploadParams);
                if (uploadResult != null && uploadResult.StatusCode == System.Net.HttpStatusCode.OK)
                    return uploadResult.PublicId;
                else
                    return null;
            }
            catch (Exception)
            {
                // Cloudinary could not be reached
                return null;
            }
        }

        // Small square image for the history list
        public string GetThumbnailUrl(string publicId)
        {
            var transformation = new Transformation()
                .Width(120).Height(120).Crop("fill").Gravity("auto");

            return client.Api.UrlImgUp.Secure(true).Transform(transformation).BuildUrl(publicId);
        }

        // Bigger image for the result page, never wider than 800 pixels
        public string GetLargeUrl(string publicId)
        {
            var transformation = new Transformation().Width(800).Crop("limit");

            return client.Api.UrlImgUp.Secure(true).Transform(transformation).BuildUrl(publicId);
        }
    }
}