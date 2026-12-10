using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;
using System.ComponentModel.DataAnnotations.Schema;
using ExamStarterApi.Domain;

namespace ExamStarterApi.Domain
{
    public class Order
    {
        public int Id { get; set; }
        [Required, MaxLength(200)]
        public string CustomerName { get; set; }
        [EmailAddress, MaxLength(300)]
        public string CustomerEmail { get; set; }
        public DateTime OrderDate { get; set; }
        public bool IsCompleted { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
