using Example;

namespace _Example
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            var userRepo = new InMemoryRepository<User>();
            var messageRepo = new InMemoryRepository<Message>();
            var auth = new AuthService(userRepo);
            var messaging = new MessagingService(userRepo, messageRepo, auth);

            // Kullanıcı oluşturma
            auth.Register("Ali", "12345678", "Ali", "Yılmaz", "ali@example.com");
            auth.Register("Ayşe", "87654321", "Ayşe", "Demir", "ayse@example.com");

            Console.WriteLine("Kayıtlı kullanıcılar:");
            foreach (var user in userRepo.GetAll())
            {
                Console.WriteLine(user);
            }

            auth.Login("Ali", "12345678");
            messaging.SendMessage("Ayşe", "naber?");
            auth.Logout();

            // Ayşe giriş yap mesajlarını gör
            auth.Login("Ayşe", "87654321");
            Console.WriteLine("\n Ayşe'nin gelen kutusu:");
            messaging.ShowInbox();

            // Ayşe cevap gönderir
            var ali = userRepo.GetAll().Find(u => u.UserName == "Ali");
            if (ali != null)
            {
                messaging.Reply(ali.Id, "iyi ,sen");
            }

            auth.Logout();

            // Ali tekrar giriş yapar ve gelen kutusunu görür
            auth.Login("Ali", "12345678");
            Console.WriteLine("\nAli'nin gelen kutusu:");
            messaging.ShowInbox();

            Console.WriteLine("\n Bittiiiiiiiiiiii");
        }
    }

}

