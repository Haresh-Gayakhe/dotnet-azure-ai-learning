using ExpenseTracker.API.DTOs;
using ExpenseTracker.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExpensesController : Controller
    {

        private readonly IExpenseService _expenseService;

        public ExpensesController(IExpenseService expenseService)
        {
            _expenseService = expenseService;
        }

        // GET: api/expenses
        [HttpGet]
        public IActionResult GetAllExpenses()
        {
            var expenses = _expenseService.GetAllExpenses();
            return Ok(expenses);
        }

        // GET: api/expenses/2
        [HttpGet("{id:int}")]
        public IActionResult GetExpenseById(int id)
        {
            var expense = _expenseService.GetExpenseById(id);

            if (expense == null)
                return NotFound($"Expense with ID {id} not found.");

            return Ok(expense);
        }

        // POST: api/expenses
        [HttpPost]
        public IActionResult CreateExpense([FromBody] CreateExpenseRequest request)
        {
            var expense = _expenseService.CreateExpense(request);

            return CreatedAtAction(
                nameof(GetExpenseById), 
                new { id = expense.Id }, 
                expense);
        }

        // PUT: api/expenses/2
        [HttpPut("{id:int}")]
        public IActionResult UpdateExpense(int id, [FromBody] CreateExpenseRequest request)
        {
            
            var expense = _expenseService.UpdateExpense(id, request);

            if (expense == null)
                return NotFound($"Expense with ID {id} not found.");

            return Ok(expense);
        }

        // DELETE: api/expenses/2
        [HttpDelete("{id:int}")]
        public IActionResult DeleteExpense(int id)
        {
          
            var deleted = _expenseService.DeleteExpense(id);

            if (!deleted)
                return NotFound($"Expense with ID {id} not found.");

            return NoContent();
        }

        // GET: api/expenses/category/Food
        [HttpGet("category/{category}")]
        public IActionResult GetExpensesByCategory(string category)
        {
            var expenses = _expenseService.GetExpensesByCategory(category);

            return Ok(expenses);
        }

        // GET: api/expenses/search?minAmount=500
        [HttpGet("search")]
        public IActionResult SearchExpenses([FromQuery] decimal? minAmount)
        {
            var expenses = _expenseService.SearchExpenses(minAmount);

            return Ok(expenses);
        }

        // GET: api/expenses/summary
        [HttpGet("summary")]
        public IActionResult GetExpenseSummary()
        {
            var summary = _expenseService.GetExpenseSummary();

            return Ok(summary);
        }

        // GET: api/expenses/search/3
        [HttpGet("recent/{count:int?}")]
        public IActionResult GetRecentExpenses(int count = 2)
        {
            if (count < 1 || count > 100)
                return BadRequest("Count must be between 1 and 100.");

            var expenses = _expenseService.GetRecentExpenses(count);

            return Ok(expenses);
        }
    }
}
