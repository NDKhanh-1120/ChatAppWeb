using ChatAppWeb.Data;
using ChatAppWeb.Data.Models;
using Microsoft.AspNetCore.SignalR;

namespace ChatAppWeb.Hubs
{
    public class ChatHub : Hub
    {
        private readonly ApplicationDbContext _context;

        public ChatHub(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task SendMessage(string receiverId, string messageText)
        {
            var senderId = Context.UserIdentifier;
            if (string.IsNullOrEmpty(senderId) || string.IsNullOrEmpty(receiverId))
                return;

            // Persist message
            var msg = new ChatMessage
            {
                SenderId = senderId,
                ReceiverId = receiverId,
                MessageText = messageText,
                Timestamp = DateTime.UtcNow
            };
            _context.ChatMessages.Add(msg);
            await _context.SaveChangesAsync();

            // Send to receiver
            await Clients.User(receiverId).SendAsync("ReceiveMessage", senderId, messageText);
        }
    }

}
