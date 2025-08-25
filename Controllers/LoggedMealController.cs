using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TestProject.Models;
using TestProject.Services.Interfaces;

namespace TestProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoggedMealController : ControllerBase
    {
        private ILoggedMealService m_loggedMealService;

        public LoggedMealController(ILoggedMealService loggedMealService)
        {
            m_loggedMealService = loggedMealService;
        }

        [HttpGet("{id}")]
        public ActionResult GetLoggedMeals(int profileId)
        {
            List<LoggedMeal> loggedMeals = m_loggedMealService.GetLoggedMeals(profileId);
            return Ok(loggedMeals);
        }

        [HttpPost]
        public async Task<ActionResult> LogMeal(LoggedMeal meal)
        {
            bool success = await m_loggedMealService.LogMeal(meal);

            if (!success)
                return BadRequest();

            return Ok();
        }
    }
}
