using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExpensesController : Controller
    {

        private static readonly List<Expense> Expenses = new()
        {
            new Expense{Id = 1, Category = "Food", Amount = 250},
            new Expense{Id = 2, Category = "Travel", Amount = 500},
            new Expense{Id = 3, Category = "Shopping", Amount = 1200},
            new Expense{Id = 4, Category = "Food", Amount = 350},
        };

        // GET: api/expenses
        [HttpGet]
        public IActionResult GetAllExpenses()
        {
            return Ok(Expenses);
        }

        // GET: api/expenses/2
        [HttpGet("{id:int}")]
        public IActionResult GetExpenseById(int id)
        {
            var expense = Expenses.FirstOrDefault(e => e.Id == id);

            if(expense == null)
                return NotFound($"Expense with ID {id} not found.");

            return Ok(expense);
        }

        // GET: api/expenses/category/Food
        [HttpGet("category/{category}")]
        public IActionResult GetExpensesByCategory(string category)
        {
            var expenses = Expenses
                .Where(e => e.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
                .ToList();

            return Ok(expenses);
        }

        // GET: api/expenses/search?minAmount=500
        [HttpGet("search")]
        public IActionResult SearchExpenses([FromQuery] decimal? minAmount)
        {
            var expenses = Expenses.Where(e => e.Amount >= minAmount).ToList();

            return Ok(expenses);
        }
        // GET: api/expenses/summary
        [HttpGet("summary")]
        public IActionResult GetExpensesSummary()
        {
            var summary = new
            {
                TotalExpenses = Expenses.Count,
                TotalAmount = Expenses.Sum(e => e.Amount),
                HighestExpense = Expenses.Max(e => e.Amount)
            };

            return Ok(summary);
        }

        [HttpGet("recent/{count:int?}")]
        public IActionResult GetRecentExpenses(int count = 2)
        {
            if (count < 1 || count > 100)
                return BadRequest("Count must be between 1 and 100.");

            var expenses = Expenses
                .OrderByDescending(e => e.Id)
                .Take(count)
                .ToList();

            return Ok(expenses);
        }
    }

    public class Expense
    {
        public int Id { get; set; }
        public string Category { get; set; }
        public decimal Amount { get; set; }
    }
}
