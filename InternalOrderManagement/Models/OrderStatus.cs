/// <summary>
/// In der Datenbank wird die OrderStatus-Entität als separate Tabelle "OrderStatuses" angelegt.
/// </summary>
using System.ComponentModel.DataAnnotations;
namespace InternalOrderManagement.Models
{
    public class OrderStatus
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string StatusName { get; set; } = string.Empty;

        public ICollection<Order>? Orders { get; set; }
    }
}