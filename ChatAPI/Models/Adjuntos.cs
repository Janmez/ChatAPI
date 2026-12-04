namespace ChatAPI.Models
{
    public class Adjuntos
    {
        public int Id { get; set; }
        public int IdMensaje { get; set; }
        public string? Url { get; set; }
        public string? Tipo { get; set; }
        public Mensajes? Mensaje { get; set; }
    }
}
