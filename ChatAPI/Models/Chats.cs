namespace ChatAPI.Models
{
    public class Chats
    {
        public int Id { get; set; }
        public int IdCliente { get; set; }
        public int IdAgente { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string? Estado { get; set; }
        // Propiedades de navegación
        public Usuarios? Cliente { get; set; }
        public Usuarios? Agente { get; set; }
        public ICollection<Mensajes> Mensajes { get; set; } = new List<Mensajes>();
    }
}
