/// <summary> Hier wird die Department-Entität definiert, 
/// die in der Datenbank als Tabelle "Departments" angelegt wird.
///</summary>
using System.ComponentModel.DataAnnotations;
namespace InternalOrderManagement.Models
{
    public class Department
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public ICollection<Order>? Orders { get; set; }
    }
}