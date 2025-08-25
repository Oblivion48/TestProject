namespace TestProject.Services.Interfaces
{
    public interface IDailyCalorieService
    {
        Task<ulong> GetTodaysCalories(int profileId);
    }
}
