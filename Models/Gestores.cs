using Microsoft.AspNetCore.Identity;

namespace MVC_NDD.Models
{
    public class Gestores
    {
        public int Id { get; set; }
        public string nome { get; set; }
        public string email { get; set; }
        public string senha { get; set; }
        public string empresa { get; set; }
        public string cargo { get; set; }
    }
}
