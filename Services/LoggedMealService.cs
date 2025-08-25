using TestProject.Data;
using TestProject.Models;
using TestProject.Services.Interfaces;

namespace TestProject.Services
{
    public class LoggedMealService : ILoggedMealService
    {
        private FoodEntryContext m_db;
        private ILogger<LoggedMealService> m_logger;

        public LoggedMealService(ILogger<LoggedMealService> logger, FoodEntryContext db)
        {
            m_db = db;
            m_logger = logger;
        }

        public async Task<bool> LogMeal(LoggedMeal meal)
        {
            Profile? profile = await m_db.Profiles.FindAsync(meal.ProfileId);

            if (profile == null)
            {
                m_logger.LogInformation("Profile {0} not found", meal.ProfileId);
                return false;
            }

            await m_db.LoggedMeals.AddAsync(meal);
            await m_db.SaveChangesAsync();
            return true;
        }

        public List<LoggedMeal> GetLoggedMeals(int profileId)
        {
            return m_db.LoggedMeals.Where(x => x.ProfileId == profileId).ToList();
        }
    }
}
