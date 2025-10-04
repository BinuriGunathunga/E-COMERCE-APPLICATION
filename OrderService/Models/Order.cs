using System.ComponentModel.DataAnnotations;

namespace OrderService.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; } = 1;

        [Required]
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        [Required]
        [Range(0.01, double.MaxValue)]
        public double UnitPrice { get; set; }

        public double TotalAmount => Quantity * UnitPrice;

        // Navigation properties (for display)
        public string? UserName { get; set; }
        public string? ProductName { get; set; }
    }
}