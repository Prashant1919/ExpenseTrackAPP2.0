using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackAPP.DB
{
    public class ApplicationDbContext :DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Model.User> Users { get; set; }
        public DbSet<Model.Expense> Expenses { get; set; }
    }
}
