using ExpenseTracker.API.DTOs;
using ExpenseTracker.API.Models;

namespace ExpenseTracker.API.Services
{
    public interface IExpenseService
    {
        List<Expense> GetAllExpenses();
        Expense? GetExpenseById(int id);
        Expense CreateExpense(CreateExpenseRequest request);
        Expense? UpdateExpense(int id, CreateExpenseRequest request);
        bool DeleteExpense(int id);
        List<Expense> GetExpensesByCategory(string category);
        List<Expense> SearchExpenses(decimal? minAmount);
        object GetExpenseSummary();
        List<Expense> GetRecentExpenses(int count);
    }
}
