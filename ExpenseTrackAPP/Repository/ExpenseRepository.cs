using ExpenseTrackAPP.Model;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackAPP.Repository
{
    public class ExpenseRepository : IExpenseRepository
    {
        private readonly DB.ApplicationDbContext _context;

        public ExpenseRepository(DB.ApplicationDbContext context)
        {
            _context = context;
        }

        // Return entities, not DTOs
        public async Task<IEnumerable<Expense>> GetAllAsync()
        {
            return await _context.Expenses
                .Include(e => e.User) // Eager load related User
                .ToListAsync();
        }

        public async Task<Expense?> GetByIdAsync(int id)
        {
            return await _context.Expenses
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.ExpenseId == id);
        }

        public async Task AddAsync(Expense expense)
        {
            await _context.Expenses.AddAsync(expense);
        }

        public async Task UpdateAsync(Expense expense)
        {
            _context.Expenses.Update(expense);
        }

        public async Task DeleteAsync(int id)
        {
            var expense = await _context.Expenses.FindAsync(id);
            if (expense != null)
                _context.Expenses.Remove(expense);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
