using ChatAPI.Models;
using ChatAPI.Responses;
using Microsoft.EntityFrameworkCore;
using System.Collections;

namespace ChatAPI.Services
{
    public class ChatService : IChatService
    {
        private readonly ChatContext? _db;
        public ChatService(ChatContext db)
        {
            _db=db;
        }
        public async Task<ICollection<MensajeResponse>> GetMensajesAsync()
        {
            var query = from u in _db.Usuarios
                    join c in _db.Chats on u.Id equals c.IdCliente
                    join m in _db.Mensajes on c.Id equals m.IdChat
                    where m.EsDelAgente == false
                    select new MensajeResponse{Texto= m.Texto , NombreUsuario= u.Nombre  };
            
            return await query.ToListAsync();
        }
    }
}
