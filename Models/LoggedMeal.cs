namespace TestProject.Models
{
    public class LoggedMeal
    {
        public int Id { get; set; }
        public DateTime DateLogged { get; set; }

        public int ProfileId { get; set; }
        public int MealDefinitionId { get; set; }

        public Profile Profile { get; set; }
        public MealDefinition MealDefinition { get; set; }
    }
}
