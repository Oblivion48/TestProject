using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using TestProject.Data;
using TestProject.Models;
using TestProject.Services.Interfaces;

namespace TestProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfileController : ControllerBase
    {
        private FoodEntryContext m_db;
        private IDailyCalorieService m_calorieService;

        public ProfileController(FoodEntryContext db, IDailyCalorieService calorieService)
        {
            m_db = db;
            m_calorieService = calorieService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetProfile(int id)
        {
            Profile? profile = await m_db.Profiles.FindAsync(id);

            if (profile == null)
                return NotFound();

            return Ok(profile);
        }

        [HttpGet("calorie/{id}")]
        public async Task<ActionResult> GetTodaysCalories(int id)
        {
            ulong calories = await m_calorieService.GetTodaysCalories(id);
            return Ok(calories);
        }

        [HttpPost]
        public async Task<ActionResult> CreateProfile(Profile profile)
        {
            if (profile == null)
                return BadRequest();

            Profile? existingProfile = m_db.Profiles.Where(x => x.Name == profile.Name).FirstOrDefault();

            if (existingProfile == null)
            {
                EntityEntry<Profile> result = await m_db.Profiles.AddAsync(profile);
                await m_db.SaveChangesAsync();
                return CreatedAtAction(nameof(GetProfile), new { id = result.Entity.Id }, result.Entity);
            }
            else
            {
                return Ok(existingProfile);
            }
        }
    }
}
