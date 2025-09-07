namespace ExpenseTrackAPP.Model
{
    public class Expense
    {
        public int ExpenseId { get; set; }
        public string Title { get; set; }
        public decimal Amount { get; set; }
        public string Category { get; set; }
        public DateTime ExpenseDate { get; set; }
        public string Notes { get; set; }

        // Foreign key
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
