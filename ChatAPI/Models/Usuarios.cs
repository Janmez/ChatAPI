namespace ChatAPI.Models
{
    public class Usuarios
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public string? Rol { get; set; }
        // Propiedades de navegación (Un usuario puede tener muchos chats como cliente o agente)
        public ICollection<Chats> ChatsComoCliente { get; set; } = new List<Chats>();
        public ICollection<Chats> ChatsComoAgente { get; set; } = new List<Chats>();
    }
}
