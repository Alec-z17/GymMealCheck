namespace GymMealCheck.Web.Models.Domain
{
    public class MealCheck
    {
        public Guid Id { get; set; }
        public DateTime DateCreated { get; set; }
        public string ImagePublicId { get; set; }
        public string MealName { get; set; }
        public int BalanceScore { get; set; }
        public string Feedback { get; set; }

        public Guid AppUserId { get; set; }
        public AppUser AppUser { get; set; }
    }
}