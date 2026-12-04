namespace ChatAPI.Models
{
    public class Message
    {
        public string? User { get; set; }
        public string? Text { get; set; }
        public DateTime DateMessage { get; set; }
    }
}
