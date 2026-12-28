using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExpensesController : Controller
    {
        [HttpGet]
        public IActionResult GetExpenses()
        {
            var expenses = new[]
            {
                new {Id = 1, Category = "Food", Amount = 250},
                new {Id = 2, Category = "Travel", Amount = 500},
                new {Id = 3, Category = "Shopping", Amount = 1200}
            };

            return Ok(expenses);
        }
    }
}
