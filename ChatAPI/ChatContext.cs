using ChatAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatAPI
{
    public class ChatContext : DbContext
    {
        public ChatContext(DbContextOptions<ChatContext> options) : base(options)
        {
        }

        // Aquí le decimos a EF qué tablas existen
        public DbSet<Usuarios> Usuarios { get; set; }
        public DbSet<Chats> Chats { get; set; }
        public DbSet<Mensajes> Mensajes { get; set; }
        public DbSet<Adjuntos> Adjuntos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Aquí configuramos las relaciones dobles (ej. un chat tiene un cliente y un agente)
            modelBuilder.Entity<Chats>()
                .HasOne(c => c.Cliente)
                .WithMany(u => u.ChatsComoCliente)
                .HasForeignKey(c => c.IdCliente)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Chats>()
                .HasOne(c => c.Agente)
                .WithMany(u => u.ChatsComoAgente)
                .HasForeignKey(c => c.IdAgente)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
