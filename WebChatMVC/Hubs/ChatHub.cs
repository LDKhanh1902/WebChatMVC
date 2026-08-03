using Microsoft.AspNetCore.SignalR;
using WebChatMVC.Models;

namespace WebChatMVC.Hubs
{
    public class ChatHub : Hub
    {
        public async Task SendMessage(string user, string message)
        {
            var msg = new ChatMessage
            {
                Sender = user,
                Content = message,
                Timestamp = DateTime.Now
            };

            ChatStore.Add(msg);

            await Clients.All.SendAsync("ReceiveMessage", msg.Sender, msg.Content, msg.Timestamp.ToString("HH:mm:ss"));
        }
    }
}
