using ExpenseTracker.API.DTOs;
using ExpenseTracker.API.Models;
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

        private static readonly object ExpenseLock = new();
        private static int _nextId = 5;

        // GET: api/expenses
        [HttpGet]
        public IActionResult GetAllExpenses()
        {
            lock (ExpenseLock)
            {
                return Ok(Expenses.Select(e => new Expense
                {
                    Id = e.Id,
                    Category = e.Category,
                    Amount = e.Amount,
                }).ToList());
            }
        }

        // GET: api/expenses/2
        [HttpGet("{id:int}")]
        public IActionResult GetExpenseById(int id)
        {
            lock (ExpenseLock)
            {
                var expense = Expenses.FirstOrDefault(e => e.Id == id);

                if (expense == null)
                    return NotFound($"Expense with ID {id} not found.");

                return Ok(new Expense
                {
                    Id = expense.Id,
                    Category = expense.Category,
                    Amount = expense.Amount,
                });

            }
        }

        // POST: api/expenses
        [HttpPost]
        public IActionResult CreateExpense([FromBody] CreateExpenseRequest request)
        {
            Expense expense;

            lock (ExpenseLock)
            {
                expense = new Expense
                {
                    Id = _nextId++,
                    Category = request.Category,
                    Amount = request.Amount,
                };

                Expenses.Add(expense);
            }

            return CreatedAtAction(
                nameof(GetExpenseById), 
                new { id = expense.Id }, 
                expense);
        }

        // PUT: api/expenses/2
        [HttpPut("{id:int}")]
        public IActionResult UpdateExpense(int id, [FromBody] CreateExpenseRequest request)
        {
            lock (ExpenseLock)
            {
                var expense = Expenses.FirstOrDefault(e => e.Id == id);

                if (expense == null)
                    return NotFound($"Expense with ID {id} not found.");

                expense.Category = request.Category;
                expense.Amount = request.Amount;

                return Ok(new Expense
                {
                    Id= expense.Id,
                    Category = expense.Category,
                    Amount = expense.Amount,
                });
            }
        }

        // DELETE: api/expenses/2
        [HttpDelete("{id:int}")]
        public IActionResult DeleteExpense(int id)
        {
            lock (ExpenseLock)
            {
                var expense = Expenses.FirstOrDefault(e => e.Id == id);

                if (expense == null)
                    return NotFound($"Expense with ID {id} not found.");

                Expenses.Remove(expense);
            }

            return NoContent();
        }

        // GET: api/expenses/category/Food
        [HttpGet("category/{category}")]
        public IActionResult GetExpensesByCategory(string category)
        {
            lock (ExpenseLock)
            {
                return Ok(Expenses
                    .Where(e => e.Category.Equals(
                        category, 
                        StringComparison.OrdinalIgnoreCase))
                    .Select(e => new Expense
                    {
                        Id = e.Id,
                        Category = e.Category,
                        Amount = e.Amount,
                    }).ToList());
            }
        }

        // GET: api/expenses/search?minAmount=500
        [HttpGet("search")]
        public IActionResult SearchExpenses([FromQuery] decimal? minAmount)
        {
            lock (ExpenseLock)
            {
                var query = Expenses.AsEnumerable();

                if (minAmount.HasValue)
                    query = query.Where(e => e.Amount >= minAmount.Value);

                return Ok(query.Select(e => new Expense
                {
                    Id = e.Id,
                    Category = e.Category,
                    Amount = e.Amount
                }).ToList());
            }
        }

        // GET: api/expenses/summary
        [HttpGet("summary")]
        public IActionResult GetExpensesSummary()
        {
            lock (ExpenseLock)
            {
                return Ok(new
                {
                    TotalExpenses = Expenses.Count,
                    TotalAmount = Expenses.Sum(e => e.Amount),
                    HighestExpense = Expenses.Count == 0 ? 0 : Expenses.Max(e => e.Amount)
                });
            }
        }

        // GET: api/expenses/search/3
        [HttpGet("recent/{count:int?}")]
        public IActionResult GetRecentExpenses(int count = 2)
        {
            if (count < 1 || count > 100)
                return BadRequest("Count must be between 1 and 100.");

            lock (ExpenseLock)
            {
                return Ok(Expenses
                    .OrderByDescending(e => e.Id)
                    .Take(count)
                    .Select(e => new Expense
                    {
                        Id = e.Id,
                        Category = e.Category,
                        Amount = e.Amount
                    }).ToList());
            }
        }
    }
}
