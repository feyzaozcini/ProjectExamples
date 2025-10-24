using MessageProject.Entities;
using MessageProject.Services;

namespace MessageProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var userRepo = new UserService<User>();
            var messageRepo = new MessageService<Message>(userRepo);

            try
            {
                var user1 = new User("Feyza", "Özçini", "Feyzaozcini@gmail.com", "feyzaozcini", "12345785545");
                userRepo.RegisterUser(user1);
                var user2 = new User("Zeynep", "Kara", "zeynep_kara@gmail.com", "zeynepkara", "Zeynep.123");
                userRepo.RegisterUser(user2);
                //1. Kullanıcı giriş yapıyor ve mesaj gönderiyor
                Console.WriteLine(userRepo.LoginUser(user1.Username, user1.Password));

                var message1 = new Message("Hello Zeynep!", user1.Id, user2.Id);
                messageRepo.SendMessage(message1);

                var message2 = new Message("How are you!", user1.Id, user2.Id);
                messageRepo.SendMessage(message2);

                Console.WriteLine(userRepo.Logout());

                //2. Diğer kullanıcı giriş yapıyor ve mesajlarını alıyor
                Console.WriteLine(userRepo.LoginUser(user2.Username, user2.Password));

                var messagesForZeynep = messageRepo.GetMessagesByReceiverId(user2.Id);
                foreach (var msg in messagesForZeynep)
                {
                    Console.WriteLine($"Message for Zeynep: {msg.Content} from User ID: {msg.SenderId}");
                }

                //Cevap versin
                var replyMessage = new Message("Hi Feyza! I'm good, thanks!", user2.Id, user1.Id);
                messageRepo.SendMessage(replyMessage);
                Console.WriteLine(userRepo.Logout());
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine($"Validation Error: {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Format Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected Error: {ex.Message}");
            }
        }
    }
}
