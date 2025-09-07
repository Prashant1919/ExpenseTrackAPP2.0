namespace ExpenseTrackAPP.Model
{
    public class User
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        // Navigation property (1 User → Many Expenses)
        public ICollection<Expense> Expenses { get; set; }
    }
}
