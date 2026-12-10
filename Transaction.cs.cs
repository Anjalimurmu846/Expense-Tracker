using System;

namespace ExpenseTracker
{
    public class Transaction
    {
        public int UserID { get; set; }
        public string Type { get; set; }
        public decimal Amount { get; set; }
        public string Category { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
    }
}