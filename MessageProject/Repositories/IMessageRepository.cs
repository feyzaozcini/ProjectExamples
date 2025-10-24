using MessageProject.Entities;

namespace MessageProject.Repositories
{
    public interface IMessageRepository<T> where T : Message
    {
        void SendMessage(T message);
        List<T> GetMessagesByReceiverId(Guid receiverId);
    }
}
