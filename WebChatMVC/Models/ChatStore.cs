using System.Collections.Concurrent;

namespace WebChatMVC.Models
{
    public class ChatStore
    {
        private static readonly object _lock = new object();
        private static readonly List<ChatMessage> _messages = new List<ChatMessage>();
        private const int MaxMessages = 100;

        public static void Add(ChatMessage msg)
        {
            lock (_lock)
            {
                _messages.Add(msg);
                if (_messages.Count > MaxMessages)
                    _messages.RemoveAt(0);
            }
        }

        public static List<ChatMessage> GetAll()
        {
            lock (_lock)
            {
                return new List<ChatMessage>(_messages);
            }
        }
    }
}
