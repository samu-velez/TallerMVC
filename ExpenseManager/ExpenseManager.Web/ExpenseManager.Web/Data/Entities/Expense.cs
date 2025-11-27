using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpenseManager.Web.Data.Entities
{
    public class Expense
    {
        [Key]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "El monto del gasto es obligatorio")]
        [Range(1, int.MaxValue, ErrorMessage = "El monto debe ser un número entero mayor que 0")]
        public int Amount { get; set; }

        [Required(ErrorMessage = "La fecha del gasto es obligatoria")]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una categoría")]
        public Guid CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }

        [MaxLength(255)]
        public string? Description { get; set; }
    }
}
