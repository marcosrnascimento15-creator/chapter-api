using Chapter.WebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace Chapter.WebApi.Contexts
{
    public class ChapterContext : DbContext
    {
        public ChapterContext(DbContextOptions<ChapterContext> options) : base(options) { }

        public DbSet<Livro> Livros { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Livro>(e =>
            {
                e.ToTable("Livros");
                e.Property(l => l.Titulo).HasMaxLength(150).IsRequired();
            });

            modelBuilder.Entity<Usuario>(e =>
            {
                e.ToTable("Usuarios");
                e.HasIndex(u => u.Email).IsUnique();
                e.Property(u => u.Email).HasMaxLength(255).IsRequired();
                e.Property(u => u.Senha).HasMaxLength(120).IsRequired();
                e.Property(u => u.Tipo).HasMaxLength(20).IsRequired();
            });
        }
    }
}
