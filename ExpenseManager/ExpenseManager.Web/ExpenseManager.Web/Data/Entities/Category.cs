using System.ComponentModel.DataAnnotations;

namespace ExpenseManager.Web.Data.Entities
{
    public class Category
    {
        [Key]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "El nombre de la categoría es obligatorio")]
        [MaxLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres")]
        public string Name { get; set; }

        public ICollection<Expense>? Expenses { get; set; }
    }
}
