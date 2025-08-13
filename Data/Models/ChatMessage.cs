using Microsoft.AspNetCore.Identity;

namespace ChatAppWeb.Data.Models
{
    public class ApplicationUser : IdentityUser
    {
        // You can add custom profile fields here later
    }

    // Models/ChatMessage.cs
    public class ChatMessage
    {
        public int Id { get; set; }
        public string SenderId { get; set; }
        public string ReceiverId { get; set; }
        public string MessageText { get; set; }
        public DateTime Timestamp { get; set; }
    }

}
