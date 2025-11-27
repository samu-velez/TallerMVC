using Microsoft.AspNetCore.Mvc;
using TipCalculator.Web.Data;
using TipCalculator.Web.Data.Entities;

namespace TipCalculator.Web.Controllers
{
    public class TipController : Controller
    {
        private readonly DataContext _context;

        public TipController(DataContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new Tip());
        }

        [HttpPost]
        public IActionResult Index(Tip model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Calcular la propina
            model.TipAmount = model.BillAmount * (model.TipPercentage / 100);
            model.TotalWithTip = model.BillAmount + model.TipAmount;

            if (model.RoundTotal)
            {
                model.TotalWithTip = Math.Ceiling(model.TotalWithTip);
            }

            model.PerPersonAmount = model.TotalWithTip / model.PeopleCount;

            // Guardar el cálculo en base de datos
            _context.Tips.Add(model);
            _context.SaveChanges();

            ViewBag.Success = "✅ Cálculo realizado correctamente";
            return View(model);
        }

        [HttpGet]
        public IActionResult History()
        {
            var tips = _context.Tips
                .OrderByDescending(t => t.Id)
                .Take(10)
                .ToList();

            return View(tips);
        }
    }
}