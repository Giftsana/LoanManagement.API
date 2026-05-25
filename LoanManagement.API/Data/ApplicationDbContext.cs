using Microsoft.EntityFrameworkCore;
using LoanManagement.API.Models;

namespace LoanManagement.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
                
        }
        public DbSet<ApplicationUser> Users { get; set; }
        public DbSet<Loan> Loans { get; set; }
    }
}
