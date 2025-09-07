using ExpenseTrackAPP.DTO;
using ExpenseTrackAPP.Model;
using ExpenseTrackAPP.Repository;

namespace ExpenseTrackAPP.Service
{
    public class ExpenseService : IExpenseService
    {
        private readonly IExpenseRepository _expenseRepository;

        public ExpenseService(IExpenseRepository expenseRepository)
        {
            _expenseRepository = expenseRepository;
        }

        // Return DTOs for read operations
        public async Task<IEnumerable<ExpenseDto>> GetAllAsync()
        {
            var expenses = await _expenseRepository.GetAllAsync();
            return expenses.Select(e => new ExpenseDto
            {
                ExpenseId = e.ExpenseId,
                Title = e.Title,
                Amount = e.Amount,
                Category = e.Category,
                ExpenseDate = e.ExpenseDate,
                Notes = e.Notes,
                UserId = e.UserId,
                UserName = e.User != null ? e.User.Name : "Unknown"
            });
        }

        public async Task<ExpenseDto?> GetByIdAsync(int id)
        {
            var e = await _expenseRepository.GetByIdAsync(id);
            if (e == null) return null;

            return new ExpenseDto
            {
                ExpenseId = e.ExpenseId,
                Title = e.Title,
                Amount = e.Amount,
                Category = e.Category,
                ExpenseDate = e.ExpenseDate,
                Notes = e.Notes,
                UserId = e.UserId,
                UserName = e.User != null ? e.User.Name : "Unknown"
            };
        }

        // Map DTO → Entity for Add
        public async Task<ExpenseDto> AddAsync(ExpenseDto dto)
        {
            var expense = new Expense
            {
                Title = dto.Title,
                Amount = dto.Amount,
                Category = dto.Category,
                ExpenseDate = dto.ExpenseDate,
                Notes = dto.Notes,
                UserId = dto.UserId
            };

            await _expenseRepository.AddAsync(expense);
            await _expenseRepository.SaveAsync();

            // Return DTO with generated ID
            dto.ExpenseId = expense.ExpenseId;
            dto.UserName = expense.User != null ? expense.User.Name : "Unknown";

            return dto;
        }

        // Map DTO → Entity for Update
        public async Task<ExpenseDto> UpdateAsync(int id, ExpenseDto dto)
        {
            var existingExpense = await _expenseRepository.GetByIdAsync(id);
            if (existingExpense == null)
                throw new Exception("Expense not found");

            existingExpense.Title = dto.Title;
            existingExpense.Amount = dto.Amount;
            existingExpense.Category = dto.Category;
            existingExpense.ExpenseDate = dto.ExpenseDate;
            existingExpense.Notes = dto.Notes;
            existingExpense.UserId = dto.UserId;

            _expenseRepository.UpdateAsync(existingExpense);
            await _expenseRepository.SaveAsync();

            dto.ExpenseId = existingExpense.ExpenseId;
            dto.UserName = existingExpense.User != null ? existingExpense.User.Name : "Unknown";

            return dto;
        }

        public async Task DeleteAsync(int id)
        {
            await _expenseRepository.DeleteAsync(id);
            await _expenseRepository.SaveAsync();
        }
    }
}
