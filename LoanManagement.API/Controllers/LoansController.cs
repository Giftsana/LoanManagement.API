using Microsoft.AspNetCore.Mvc;
using LoanManagement.API.Data;
using LoanManagement.API.DTO;
using LoanManagement.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

//API endpoints
//GET /api/loans
//GET /api/loans/{id}
//POST /api/loans
//PUT /api/loans/{id}
//DELETE /api/loans/{id}

namespace LoanManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LoansController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public LoansController(ApplicationDbContext context)
        {
            _context = context;        
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LoanResponse>>> GetLoans()
        {
            var loans = await _context.Loans
                .AsNoTracking()
                .Select(loan => new LoanResponse
                {
                    Id = loan.Id,
                    CustomerName = loan.CustomerName,
                    Amount = loan.Amount,
                    InterestRate = loan.InterestRate,
                    TermMonths = loan.TermMonths,
                    Status = loan.Status,
                    CreatedDate = loan.CreatedDate
                }).ToListAsync();

            return Ok(loans);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<LoanResponse>> GetLoanById(int id)
        {
            var loan = await _context.Loans
                .AsNoTracking()
                .Where(l => l.Id == id)
                .Select(l => new LoanResponse
                {
                    Id = l.Id,
                    CustomerName = l.CustomerName,
                    Amount = l.Amount,
                    InterestRate = l.InterestRate,
                    TermMonths = l.TermMonths,
                    Status = l.Status,
                    CreatedDate = l.CreatedDate
                })
                .FirstOrDefaultAsync();
            if (loan == null)
                return NotFound($"Loan with id {id} was not found");
            return Ok(loan);
        }

        [HttpPost]
        public async Task<ActionResult<LoanResponse>> CreateLoan(CreateLoanRequest request)
        {
            var loan = new Loan
            {
                CustomerName = request.CustomerName,
                Amount = request.Amount,
                InterestRate = request.InterestRate,
                TermMonths = request.TermMonths,
                Status = "Pending",
                CreatedDate = DateTime.UtcNow
            };

            _context.Loans.Add(loan);
            await _context.SaveChangesAsync();

            var response = new LoanResponse
            {
                Id = loan.Id,
                CustomerName = loan.CustomerName,
                Amount = loan.Amount,
                InterestRate = loan.InterestRate,
                TermMonths = loan.TermMonths,
                Status = loan.Status,
                CreatedDate = loan.CreatedDate
            };
            return CreatedAtAction(nameof(GetLoanById), new { id = loan.Id }, response);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateLoan(int id, UpdateLoanRequest request)
        {
            var loan = await _context.Loans.FindAsync(id);

            if (loan == null)
                return NotFound($"Loan with id {id} was not found");

            loan.CustomerName = request.CustomerName;
            loan.Amount = request.Amount;
            loan.InterestRate = request.InterestRate;
            loan.TermMonths = request.TermMonths;
            loan.Status = request.Status;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteLoan(int id)
        {
            var loan = await _context.Loans.FindAsync(id);

            if (loan == null)
                return NotFound($"Loan with id {id} was not found");

            _context.Loans.Remove(loan);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
