namespace ChatAPI.Models
{
    public class Mensajes
    {
        public int Id { get; set; }
        public int IdChat { get; set; }
        public string? Texto { get; set; }
        public DateTime FechaEnvio { get; set; }
        public bool EsDelAgente { get; set; }
        public Chats? Chat { get; set; }
        public ICollection<Adjuntos> Adjuntos { get; set; } = new List<Adjuntos>();
    }
}
