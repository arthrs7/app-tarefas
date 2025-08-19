using app_tarefas.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace app_tarefas.Data
{
    // Altere de IdentityDbContext para IdentityDbContext<ApplicationUser>
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Tipo> Tipos { get; set; } = null!;
        public DbSet<Tarefa> Tarefas { get; set; } = null!;
    }
}
