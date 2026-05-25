using System.ComponentModel.DataAnnotations;

namespace LoanManagement.API.DTO
{
    public class UpdateLoanRequest
    {
        [Required]
        [MaxLength(100)]
        public string CustomerName { get; set; } = string.Empty;
        [Range(1, 10000000)]
        public decimal Amount { get; set; }
        [Range(0.1, 100)]
        public decimal InterestRate { get; set; }
        [Range(1, 360)]
        public int TermMonths { get; set; }
        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = string.Empty;
    }
}
