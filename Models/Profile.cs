namespace TestProject.Models
{
    public class Profile
    {
        public int Id { get; set; }
        public required string Name { get; set; }

        public int LoggedMealId { get; set; }
        public List<LoggedMeal>? LoggedMeals { get; set; } = new List<LoggedMeal>();
    }
}
