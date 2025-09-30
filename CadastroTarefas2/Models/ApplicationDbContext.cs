using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.EntityFrameworkCore;

namespace CadastroTarefas2.Models
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet <Tarefas> Tarefas { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Tarefas>()
                .ToTable("Tarefa")//Nome da tabela no banco de dados
                .HasKey(t => t.IdTarefa);
        }
        
    }
}
