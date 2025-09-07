using ExpenseTrackAPP.DTO;

namespace ExpenseTrackAPP.Service
{
    public interface IExpenseService
    {
        // Return DTOs for read operations
        Task<IEnumerable<ExpenseDto>> GetAllAsync();
        Task<ExpenseDto?> GetByIdAsync(int id);

        // Accept DTOs for write operations
        Task<ExpenseDto> AddAsync(ExpenseDto dto);
        Task<ExpenseDto> UpdateAsync(int id, ExpenseDto dto);
        Task DeleteAsync(int id);
    }
}
