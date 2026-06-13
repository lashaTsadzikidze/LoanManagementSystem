using Microsoft.AspNetCore.Mvc;
using LoanManagementSystem.Application.DTOs;
using LoanManagementSystem.Application.Services;

namespace LoanManagementSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoansController : ControllerBase
    {
        private readonly ILoanService _loanService;

        public LoansController(ILoanService loanService)
        {
            _loanService = loanService;
        }

        [HttpPost("CreateApplication")]
        public async Task<IActionResult> CreateApplication([FromBody] LoanCreateDto dto)
        {
            try
            {
                var loan = await _loanService.CreateLoanApplicationAsync(dto);
                return CreatedAtAction(nameof(GetLoan), new { id = loan.Id }, loan);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetLoan(int id)
        {
            try
            {
                var loan = await _loanService.GetLoanByIdAsync(id);
                return Ok(loan);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}