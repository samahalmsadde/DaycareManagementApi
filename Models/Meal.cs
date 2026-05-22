namespace DaycareManagementApi.Models
{
    public class Meal
    {
        public int MealId { get; set; }

        public string MealName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
    }
}