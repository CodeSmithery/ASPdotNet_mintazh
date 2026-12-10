namespace ExamStarterApi.DTOs
{
    public class OrderResponse
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public DateTime OrderDate { get; set; }
        public bool IsCompleted { get; set; }
        public List<OrderItemResponse> Items { get; set; } = new();
    }
}
