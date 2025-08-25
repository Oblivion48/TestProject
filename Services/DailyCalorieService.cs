using Microsoft.EntityFrameworkCore;
using TestProject.Data;
using TestProject.Models;
using TestProject.Services.Interfaces;

namespace TestProject.Services
{
    public class DailyCalorieService : IDailyCalorieService
    {
        private FoodEntryContext m_db;

        public DailyCalorieService(FoodEntryContext db)
        {
            m_db = db;
        }

        public async Task<ulong> GetTodaysCalories(int profileId)
        {
            Profile? profile = await m_db.Profiles
                                     .Include(p => p.LoggedMeals)
                                     .FirstOrDefaultAsync(p => p.Id == profileId);

            if (profile == null || profile.LoggedMeals == null)
                return 0;

            ulong calories = 0;
            List<LoggedMeal> meals = profile.LoggedMeals.Where(x => x.DateLogged.Day == DateTime.Now.Day).ToList();

            foreach (LoggedMeal meal in meals)
                calories += meal.Calories;

            return calories;
        }
    }
}
