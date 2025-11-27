using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace PasswordGenerator.Web.Controllers
{
    public class PasswordGeneratorController : Controller
    {
        public IActionResult Index()
        {
            return View(new Data.Entities.Password());
        }

        [HttpPost]
        public IActionResult Index(Data.Entities.Password model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string lowercase = "abcdefghijklmnopqrstuvwxyz";
            string uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string numbers = "0123456789";
            string symbols = "!@#$%^&*()-_=+[]{};:,.<>?";

            var allChars = new StringBuilder();

            if (model.IncludeLowercase) allChars.Append(lowercase);
            if (model.IncludeUppercase) allChars.Append(uppercase);
            if (model.IncludeNumbers) allChars.Append(numbers);
            if (model.IncludeSymbols) allChars.Append(symbols);

            if (allChars.Length == 0)
            {
                ModelState.AddModelError("", "Debes seleccionar al menos un tipo de carácter.");
                return View(model);
            }

            var random = new Random();
            var password = new StringBuilder();

            for (int i = 0; i < model.Length; i++)
            {
                int index = random.Next(allChars.Length);
                password.Append(allChars[index]);
            }

            model.GeneratedPassword = password.ToString();

            return View(model);
        }
    }
}
