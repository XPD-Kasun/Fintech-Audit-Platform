namespace TransactGuard.Models
{
    public class Payment
    {
        public int CustomerId { get; set; }
        public decimal Amount { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
