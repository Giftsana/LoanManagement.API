namespace LoanManagement.API.Models
{
    public class Loan
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public decimal InterestRate { get; set; }
        public int TermMonths { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
