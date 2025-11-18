using Microsoft.AspNetCore.Identity;

namespace MVC_NDD.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        public string nome { get; set; }
        public string email { get; set; }

        public string senha { get; set; }
        public DateOnly DataDeNascimento { get; set; }
        public string PlanoDePagamento { get; set; }
    }
}
