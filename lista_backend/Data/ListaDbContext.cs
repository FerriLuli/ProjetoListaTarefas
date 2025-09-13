using lista_backend.Models;
using Microsoft.EntityFrameworkCore;

namespace lista_backend.Data
{
    public class ListaDbContext : DbContext
    {
        public ListaDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Tarefa> Tarefas { get; set; }
        public DbSet<Categoria> Categorias { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Tarefa>()       
                .HasOne(t => t.Categoria)            //Relação 1:1 Tarefa com Categoria
                .WithMany(c => c.Tarefas)            //Relação 1:N Categoria com Tarefa
                .HasForeignKey(t => t.CategoriaId); //FK da tabela Tarefa para a tabela Categoria
            base.OnModelCreating(modelBuilder);
        }
    }
}