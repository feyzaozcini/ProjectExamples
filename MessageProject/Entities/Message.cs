namespace MessageProject.Entities
{
    public class Message
    {
        public Guid Id { get; }
        private string _content;
        private Guid _senderId;
        private Guid _recevierId;
        private DateTime SentAt;

        public Message(string content, Guid senderId, Guid recevierId)
        {
            Id = Guid.NewGuid();
            Content = content;
            SenderId = senderId;
            RecevierId = recevierId;
            SentAt = DateTime.Now;
        }

        public Guid RecevierId
        {
            get { return _recevierId; }
            set
            {
                if (value == Guid.Empty)
                    throw new ArgumentNullException("Receiver");
                _recevierId = value;
            }
        }

        public Guid SenderId
        {
            get { return _senderId; }
            set
            {
                if (value == Guid.Empty)
                    throw new ArgumentNullException("Sender");
                _senderId = value;
            }
        }

        public string Content
        {
            get { return _content; }
            set
            {
                if (value.Length < 1)
                {
                    value = value.PadLeft(1, '#');
                }
                _content = value;
            }
        }

    }
}
