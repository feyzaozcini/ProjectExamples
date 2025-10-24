using MessageProject.Entities;
using MessageProject.Repositories;

namespace MessageProject.Services
{
    public class MessageService<T> : IMessageRepository<T> where T : Message
    {
        private static readonly List<T> _messages = new List<T>();
        private readonly UserService<User> _userRepo;

        public MessageService(UserService<User> userRepo)
        {
            _userRepo = userRepo;
        }

        public void SendMessage(T message)
        {
            var loggedInUser = _userRepo.GetLoggedInUser();
            if (loggedInUser == null)
            {
                throw new Exception("You must be logged in to send a message.");
            }

            if (message.SenderId != loggedInUser.Id)
            {
                throw new Exception("You can only send messages as the logged-in user.");
            }

            _messages.Add(message);
            Console.WriteLine($"Message sent to user {message.RecevierId} at {DateTime.Now}");
        }

        public List<T> GetMessagesByReceiverId(Guid receiverId)
        {
            return _messages.Where(m => m.RecevierId == receiverId).ToList();
        }
    }
}
