using Microsoft.AspNetCore.Identity;
namespace MVC_NDD.Models
{
    public class Empresa
    {
        public int Id { get; set; }
        public string razaoSocial { get; set; }
        public string cnpj { get; set; }
        public string iss { get; set; }
        public string ramodeatuacao { get; set; }
    }
}
