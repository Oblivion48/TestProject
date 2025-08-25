using Microsoft.EntityFrameworkCore;
using TestProject.Models;

namespace TestProject.Data
{
    public class FoodEntryContext : DbContext
    {
        public string DbPath { get; }

        public DbSet<Profile> Profiles { get; set; }
        public DbSet<LoggedMeal> LoggedMeals { get; set; }

        public FoodEntryContext()
        {
            var folder = Environment.SpecialFolder.LocalApplicationData;
            var path = Environment.GetFolderPath(folder);
            DbPath = Path.Join(path, "FoodDatabase.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder options) => options.UseSqlite($"Data Source={DbPath};foreign keys=true;");
    }
}
