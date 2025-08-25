using Microsoft.EntityFrameworkCore;
using TestProject.Models;

namespace TestProject.Data
{
    public class FoodEntryContext : DbContext
    {
        public string DbPath { get; }

        public DbSet<FoodDefinition> FoodDefinitions;
        public DbSet<MealDefinition> MealDefinitions;
        public DbSet<Profile> Profiles;
        public DbSet<LoggedMeal> LoggedMeals;

        public FoodEntryContext()
        {
            var folder = Environment.SpecialFolder.LocalApplicationData;
            var path = Environment.GetFolderPath(folder);
            DbPath = Path.Join(path, "FoodDatabase.db");
        }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite($"Data Source={DbPath}");
        }
    }
}
