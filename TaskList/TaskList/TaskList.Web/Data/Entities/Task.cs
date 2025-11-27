using System.ComponentModel.DataAnnotations;

namespace TaskList.Web.Data.Entities
{
    public class Task
    {
        [Key]
        public Guid Id { get; set; }

        [MaxLength(128, ErrorMessage = "El campo '{0}' no puede tener más de '{1}' caracteres")]
        [Required(ErrorMessage ="Es obligatorio ingresar el nombre de la tarea")]
        [Display(Name ="Título")]
        public string Title { get; set; }

        [MaxLength(512, ErrorMessage = "El campo '{0}' no puede tener más de '{1}' caracteres")]
        [Required(ErrorMessage = "Es requerido ingresar una descripcion de la tarea")]
        [Display(Name = "Descripcion")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Es necesario saber si la tarea fue completada o no")]
        [Display(Name = "¿Completada?")]
        public bool IsCompleted { get; set; }

        [Required(ErrorMessage = "Es necesaria la fecha de creación de la tarea")]
        public required DateTime CreatedAt { get; set; }
    }
}
