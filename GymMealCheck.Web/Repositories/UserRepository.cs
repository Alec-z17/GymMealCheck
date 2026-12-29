using GymMealCheck.Web.Data;
using GymMealCheck.Web.Models.Domain;

namespace GymMealCheck.Web.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly MealDbContext dbContext;

        public UserRepository(MealDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public AppUser? Get(string username)
        {
            return dbContext.AppUsers.FirstOrDefault(x => x.Username == username);
        }

        public AppUser Add(AppUser user)
        {
            dbContext.AppUsers.Add(user);
            dbContext.SaveChanges();
            return user;
        }
    }
}