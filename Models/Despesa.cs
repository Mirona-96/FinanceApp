using System.ComponentModel.DataAnnotations;

namespace FinanceApp.Models
{
    public class Despesa
    {
        public int Id { get; set; }
        [Required]
        public string Descricao { get; set; } = null!;

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Montante tem que ser maior que '0'")]
        public double Montante { get; set; }

        [Required(ErrorMessage = "Tem que atribuir uma categoria a despesa")]
        public string Categoria { get; set; } = null!;
        public DateTime Data {  get; set; } = DateTime.Now;
    }
}
