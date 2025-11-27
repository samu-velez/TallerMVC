using System.ComponentModel.DataAnnotations;

namespace PasswordGenerator.Web.Data.Entities
{
    public class Password
    {
        [Range(4, 50, ErrorMessage = "La longitud debe estar entre 4 y 50 caracteres.")]
        [Display(Name = "Longitud de la contraseña")]
        public int Length { get; set; } = 12;

        [Display(Name = "Incluir letras minúsculas")]
        public bool IncludeLowercase { get; set; } = true;

        [Display(Name = "Incluir letras mayúsculas")]
        public bool IncludeUppercase { get; set; } = true;

        [Display(Name = "Incluir números")]
        public bool IncludeNumbers { get; set; } = true;

        [Display(Name = "Incluir símbolos")]
        public bool IncludeSymbols { get; set; } = true;

        public string? GeneratedPassword { get; set; }
    }
}
