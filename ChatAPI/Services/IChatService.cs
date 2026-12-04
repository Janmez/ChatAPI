using ChatAPI.Models;
using ChatAPI.Responses;

namespace ChatAPI.Services
{
    public interface IChatService 
    {
        public Task<ICollection<MensajeResponse>> GetMensajesAsync();
    }
}
