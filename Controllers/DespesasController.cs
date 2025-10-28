using FinanceApp.Data;
using FinanceApp.Data.Services;
using FinanceApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanceApp.Controllers
{
    public class DespesasController : Controller
    {
        //private readonly FinanceAppContext _context;
        private readonly IDespesaServices _despesaServices;


        public DespesasController(IDespesaServices despesaServices)
        {
            _despesaServices = despesaServices;
        }

        //Listar
        public async Task<IActionResult> Index()
        {
            var despesas = await _despesaServices.GetAll();
            return View(despesas);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Despesa despesa)
        {
            if (ModelState.IsValid)
            {
                await _despesaServices.Add(despesa);
                //await _context.SaveChangesAsync();

                return RedirectToAction("Index"); //apos submeter retorna a pagina inicial
            }
            return View(despesa);
        }


        public async Task <IActionResult> Edit(int id)
        {
            var despesa = await _despesaServices.GetByIdAsync(id);
            if (despesa == null) return NotFound();
            return View(despesa);
        }

        [HttpPost]
        public async Task<IActionResult>Edit(int id, Despesa despesa)
        {
            if (id != despesa.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                await _despesaServices.Edit(id, despesa);
                return RedirectToAction("Index"); //apos submeter retorna a pagina inicial
            }
            return View(despesa);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>Delete(int id)
        {
            await _despesaServices.Delete(id);
            return RedirectToAction(nameof (Index)); //apos submeter retorna a pagina inicial
        }

        public IActionResult GetChart()
        {
            var data = _despesaServices.GetChartData();
            return Json(data);
        }
    }
}
