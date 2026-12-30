using ExpenseTracker.API.DTOs;
using ExpenseTracker.API.Models;

namespace ExpenseTracker.API.Services
{
    public class ExpenseService : IExpenseService
    {
        private static readonly List<Expense> _expenses = new()
        {
            new Expense{Id = 1, Category = "Food", Amount = 250},
            new Expense{Id = 2, Category = "Travel", Amount = 500},
            new Expense{Id = 3, Category = "Shopping", Amount = 1200},
            new Expense{Id = 4, Category = "Food", Amount = 350},
        };

        private readonly object _lock = new();
        private int _nextId = 5;

        public List<Expense> GetAllExpenses()
        {
            lock (_lock)
            {
                return _expenses.Select(CopyExpense).ToList();
            }
        }

        public Expense? GetExpenseById(int id)
        {
            lock(_lock)
            {
                var expense = _expenses.FirstOrDefault(e => e.Id == id);
                
                return expense == null ? null : CopyExpense(expense);
            }
        }

        public Expense CreateExpense(CreateExpenseRequest request)
        {
            lock ( _lock)
            {
                var expense = new Expense
                {
                    Id = _nextId++,
                    Category = request.Category,
                    Amount = request.Amount,
                };

                _expenses.Add(expense);

                return CopyExpense(expense);
            }
        }

        public Expense? UpdateExpense(int id, CreateExpenseRequest request)
        {
            lock( _lock)
            {
                var expense = _expenses.FirstOrDefault(e => e.Id == id);

                if (expense == null)
                    return null;

                expense.Category = request.Category;
                expense.Amount = request.Amount;

                return CopyExpense(expense);
            }
        }

        public bool DeleteExpense(int id)
        {
            lock (_lock)
            {
                var expense = _expenses.FirstOrDefault(e => e.Id == id);

                if(expense == null)
                    return false;

                _expenses.Remove(expense);
                return true;
            }
        }

        public List<Expense> GetExpensesByCategory(string category)
        {
            lock (_lock)
            {
                return _expenses
                    .Where(e => e.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
                    .Select(CopyExpense) 
                    .ToList();
            }
        }

        public List<Expense> SearchExpenses(decimal? minAmount)
        {
            lock (_lock)
            {
                var query = _expenses.AsEnumerable();

                if(minAmount.HasValue)
                    query = query.Where(q => q.Amount >=  minAmount.Value);

                return query
                    .Select(CopyExpense)
                    .ToList();
            }
        }

        public object GetExpenseSummary()
        {
            lock(_lock)
            {
                return new
                {
                    TotalExpenses = _expenses.Count,
                    TotalAmount = _expenses.Sum(e => e.Amount),
                    HighestExpense = _expenses.Count == 0 ? 0 : _expenses.Max(e => e.Amount)
                };
            }
        }

        public List<Expense> GetRecentExpenses(int count)
        {
            lock (_lock)
            {
                return _expenses
                    .OrderByDescending(e => e.Id)
                    .Take(count)
                    .Select(CopyExpense)
                    .ToList();
            }
        }

        public static Expense CopyExpense(Expense expense)
        {
            return new Expense
            {
                Id = expense.Id,
                Category = expense.Category,
                Amount = expense.Amount,
            };
        }
    }
}
