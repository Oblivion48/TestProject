namespace TestProject.Models
{
    public class LoggedMeal
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ulong Calories { get; set; }
        public DateTime DateLogged { get; set; }
        public int ProfileId { get; set; }
    }
}
