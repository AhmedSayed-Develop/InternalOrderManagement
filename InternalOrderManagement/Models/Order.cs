using System.ComponentModel.DataAnnotations;

namespace InternalOrderManagement.Models
{
    public class Order
    {
        public int Id { get; set; }

        [StringLength(50)]
        public string OrderNumber { get; set; } = "";

        // FK -> Departments
        [Required]
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }

        [StringLength(100)]
        [Display(Name = "Ansprechpartner")]
        public string? ContactPerson { get; set; } 

        [Required, StringLength(200)]
        public string ItemName { get; set; } = string.Empty;

        [Range(1, 100000)]
        public int Quantity { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Gewünschtes Lieferdatum")]
        public DateTime? RequestedDeliveryDate { get; set; }

        // FK -> OrderStatuses
        [Required]
        public int StatusId { get; set; }
        public OrderStatus? Status { get; set; }

        [StringLength(1000)]
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}