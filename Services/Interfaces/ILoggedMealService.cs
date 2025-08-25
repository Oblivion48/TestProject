using TestProject.Models;

namespace TestProject.Services.Interfaces
{
    public interface ILoggedMealService
    {
        public Task<bool> LogMeal(LoggedMeal meal);
        public List<LoggedMeal> GetLoggedMeals(int profileId);
    }
}
