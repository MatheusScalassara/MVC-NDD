using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MVC_NDD.Models;

namespace MVC_NDD.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<MVC_NDD.Models.Cliente> Cliente { get; set; } = default!;
        public DbSet<MVC_NDD.Models.DocumentosDefinitivos> DocumentosDefinitivos { get; set; } = default!;
        public DbSet<MVC_NDD.Models.DocumentosTemporarios> DocumentosTemporarios { get; set; } = default!;
        public DbSet<MVC_NDD.Models.Empresa> Empresa { get; set; } = default!;
        public DbSet<MVC_NDD.Models.Gestores> Gestores { get; set; } = default!;
        public DbSet<MVC_NDD.Models.Terceiros> Terceiros { get; set; } = default!;
    }
}
