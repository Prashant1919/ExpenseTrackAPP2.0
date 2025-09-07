using ExpenseTrackAPP.DTO;
using ExpenseTrackAPP.Service;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTrackAPP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpenseController : ControllerBase
    {
        private readonly IExpenseService _expenseService;

        public ExpenseController(IExpenseService expenseService)
        {
            _expenseService = expenseService;
        }

        // GET: api/expense
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var expenses = await _expenseService.GetAllAsync();
            return Ok(expenses);
        }

        // GET: api/expense/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var expense = await _expenseService.GetByIdAsync(id);
            if (expense == null) return NotFound();
            return Ok(expense);
        }

        // POST: api/expense
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ExpenseDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _expenseService.AddAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = dto.ExpenseId }, dto);
        }

        // PUT: api/expense/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ExpenseDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _expenseService.UpdateAsync(id, dto);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }

            return Ok(dto);
        }

        // DELETE: api/expense/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _expenseService.DeleteAsync(id);
            return NoContent();
        }
    }
}
