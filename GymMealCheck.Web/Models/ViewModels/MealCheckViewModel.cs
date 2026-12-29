namespace GymMealCheck.Web.Models.ViewModels
{
    public class MealCheckViewModel
    {
        public Guid Id { get; set; }
        public DateTime DateCreated { get; set; }
        public string MealName { get; set; }
        public int BalanceScore { get; set; }
        public string Feedback { get; set; }
        public string ImageUrl { get; set; }
    }
}