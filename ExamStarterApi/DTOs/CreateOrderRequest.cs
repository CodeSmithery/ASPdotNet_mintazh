using System.ComponentModel.DataAnnotations;

namespace ExamStarterApi.DTOs
{
    public class CreateOrderRequest
    {
        [Required]
        public string CustomerName { get; set; } = string.Empty;

        public string? CustomerEmail { get; set; }

        [Required]
        public DateTime OrderDate { get; set; }
    }
}
