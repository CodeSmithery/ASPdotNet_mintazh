namespace ExamStarterApi.DTOs
{
    public class OrderSummary
    {
        public int OrderId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public int ItemCount { get; set; }

        public decimal TotalPrice { get; set; }
    }
}
