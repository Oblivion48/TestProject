namespace TestProject.Models
{
    public class MealDefinition
    {
        public int Id { get; set; }
        public required string MealName { get; set; }
        public required List<FoodDefinition> FoodDefinitions { get; set; }
    }
}