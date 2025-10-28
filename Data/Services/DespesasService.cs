using FinanceApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanceApp.Data.Services
{
    public class DespesasService : IDespesaServices
    {
        private readonly FinanceAppContext _context;

        public DespesasService (FinanceAppContext context)
        {
            _context = context;
        }
        public async Task Add(Despesa despesa)
        {
            _context.Despesas.Add(despesa);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Despesa>> GetAll()
        {
            var despesas = await _context.Despesas.ToListAsync();
            return despesas;
        }

        public async Task Edit(int id, Despesa despesa)
        {
            _context.Update(despesa);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var despesa = await _context.Despesas.FindAsync(id);
            if(despesa != null)
            {
                _context.Despesas.Remove(despesa);
            }
            await _context.SaveChangesAsync();
        }

        public async Task <Despesa?>GetByIdAsync(int id)
        {
            return await _context.Despesas.FirstOrDefaultAsync(d => d.Id == id);
        }

        IQueryable IDespesaServices.GetChartData()
        {
            var data = _context.Despesas
                .GroupBy(e => e.Categoria) //filtra as despesas pro categoria
                .Select(g => new
                {
                    Categoria = g.Key,
                    Total = g.Sum(e => e.Montante)
                });

            return data;
        }
    }
}
