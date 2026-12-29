namespace GymMealCheck.Web.Models.Domain
{
    public class AppUser
    {
        public Guid Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }

        public ICollection<MealCheck> MealChecks { get; set; }
    }
}