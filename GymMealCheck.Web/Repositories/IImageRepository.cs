namespace GymMealCheck.Web.Repositories
{
    public interface IImageRepository
    {
        string? Upload(IFormFile file);
        string GetThumbnailUrl(string publicId);
        string GetLargeUrl(string publicId);
    }
}