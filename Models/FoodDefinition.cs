namespace TestProject.Models
{
    public class FoodDefinition
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public ulong CalorieCount { get; set; }
    }
}