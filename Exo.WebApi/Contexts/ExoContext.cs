using Exo.WebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace Exo.WebApi.Contexts
{
    public class ExoContext : DbContext
    {
        public ExoContext(DbContextOptions<ExoContext> options) : base(options)
        {
        }

        public DbSet<Projeto> Projetos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Projeto>(entity =>
            {
                entity.ToTable("Projetos");
                entity.HasKey(p => p.Id);
                entity.Property(p => p.NomeDoProjeto).HasColumnType("varchar(150)").IsRequired();
                entity.Property(p => p.Area).HasColumnType("varchar(150)").IsRequired();
                entity.Property(p => p.Status).HasColumnType("bit");
            });
        }
    }
}
