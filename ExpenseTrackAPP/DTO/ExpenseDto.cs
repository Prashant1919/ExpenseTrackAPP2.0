namespace ExpenseTrackAPP.DTO
{
    public class ExpenseDto
    {
        public int ExpenseId { get; set; }
        public string Title { get; set; }
        public decimal Amount { get; set; }
        public string Category { get; set; }
        public DateTime ExpenseDate { get; set; }
        public string Notes { get; set; }
        public int UserId { get; set; }
        public string? UserName { get; set; } // only the user's name
    }
}
