using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.API.DTOs
{
    public class CreateExpenseRequest
    {
        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string Category { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "999999999")]
        public decimal Amount { get; set; }
    }
}
