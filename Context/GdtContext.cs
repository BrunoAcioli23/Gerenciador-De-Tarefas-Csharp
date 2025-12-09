using GerenciadorDeTarefas.Models;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorDeTarefas.Context
{
    public class GdtContext : DbContext
    {
        public GdtContext(DbContextOptions<GdtContext> options) : base(options)
        {

        }

        public DbSet<List> Listas { get; set; }
        public DbSet<Card> Cartoes { get; set; }
        public DbSet<Etiqueta> Etiquetas { get; set; }
        public DbSet<CardEtiqueta> CardEtiquetas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar relacionamento muitos-para-muitos
            modelBuilder.Entity<CardEtiqueta>()
                .HasOne(ce => ce.Card)
                .WithMany(c => c.CardEtiquetas)
                .HasForeignKey(ce => ce.CardId);

            modelBuilder.Entity<CardEtiqueta>()
                .HasOne(ce => ce.Etiqueta)
                .WithMany(e => e.CardEtiquetas)
                .HasForeignKey(ce => ce.EtiquetaId);

            // Seed - Etiquetas padrão
            modelBuilder.Entity<Etiqueta>().HasData(
                new Etiqueta { Id = 1, Nome = "Urgente", Cor = "#FF5733" },
                new Etiqueta { Id = 2, Nome = "Importante", Cor = "#FFC300" },
                new Etiqueta { Id = 3, Nome = "Bug", Cor = "#C70039" },
                new Etiqueta { Id = 4, Nome = "Melhoria", Cor = "#28B463" },
                new Etiqueta { Id = 5, Nome = "Documentação", Cor = "#3498DB" },
                new Etiqueta { Id = 6, Nome = "Teste", Cor = "#9B59B6" },
                new Etiqueta { Id = 7, Nome = "Em Progresso", Cor = "#F39C12" },
                new Etiqueta { Id = 8, Nome = "Concluído", Cor = "#2ECC71" }
            );
        }
    }
}
