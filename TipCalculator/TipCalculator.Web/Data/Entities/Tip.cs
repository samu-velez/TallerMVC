using System.ComponentModel.DataAnnotations;

namespace TipCalculator.Web.Data.Entities
{
    public class Tip
    {
        [Key]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "El monto total es obligatorio")]
        [Display(Name = "Monto total (COP)")]
        [Range(1, double.MaxValue, ErrorMessage = "Debe ingresar un valor mayor a 0")]
        public decimal BillAmount { get; set; }

        [Required(ErrorMessage = "El porcentaje es obligatorio")]
        [Display(Name = "Porcentaje de propina (%)")]
        [Range(0, 100, ErrorMessage = "El porcentaje debe estar entre 0 y 100")]
        public decimal TipPercentage { get; set; }

        [Display(Name = "Número de personas")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe haber al menos una persona")]
        public int PeopleCount { get; set; } = 1;

        [Display(Name = "Redondear total")]
        public bool RoundTotal { get; set; }

        [Display(Name = "Propina total")]
        public decimal TipAmount { get; set; }

        [Display(Name = "Total con propina")]
        public decimal TotalWithTip { get; set; }

        [Display(Name = "Total por persona")]
        public decimal PerPersonAmount { get; set; }
    }
}