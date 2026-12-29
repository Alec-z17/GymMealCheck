using GymMealCheck.Web.Models.Domain;

namespace GymMealCheck.Web.Repositories
{
    public interface IUserRepository
    {
        AppUser? Get(string username);
        AppUser Add(AppUser user);
    }
}