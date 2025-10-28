using FinanceApp.Models;

namespace FinanceApp.Data.Services
{
    public interface IDespesaServices
    {
        Task<IEnumerable<Despesa>> GetAll();
        Task Add(Despesa despesa);
        Task Edit(int id, Despesa despesa);
        Task Delete (int id);
        Task <Despesa?> GetByIdAsync(int id);
        IQueryable GetChartData();
    }
}
