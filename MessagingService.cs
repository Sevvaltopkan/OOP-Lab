using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Example
{
    public class MessagingService
    {
        private readonly IRepository<User> _userRepo;
        private readonly IRepository<Message> _messageRepo;
        private readonly AuthService _auth;

        public MessagingService(IRepository<User> userRepo, IRepository<Message> messageRepo, AuthService auth)
        {
            _userRepo = userRepo;
            _messageRepo = messageRepo;
            _auth = auth;
        }

        /// <summary>
        /// Sadece kullanıcı adıla mesaj gönderme
        /// </summary>
        /// <param name="receiverUserName"></param>
        /// <param name="content"></param>
        public void SendMessage(string receiverUserName, string content)
        {
            var sender = _auth.GetCurrentUser();
            if (sender == null)
            {
                Console.WriteLine("Önce giriş yapmalısınız.");
                return;
            }

            // Alıcıyı kullanıcı adına göre bul
            User receiver = null;
            foreach (var user in _userRepo.GetAll())
            {
                if (user.UserName == receiverUserName)
                {
                    receiver = user;
                    break;
                }
            }

            if (receiver == null)
            {
                Console.WriteLine("Kullanıcı bulunamadı.");
                return;
            }

            // Mesaj oluştur
            var message = new Message(sender.Id, receiver.Id, content);
            _messageRepo.Add(message);

            Console.WriteLine($"{sender.UserName} → {receiver.UserName} : {content}");
        }

        /// <summary>
        /// Giriş yapan kullanıcının gelen mesajlarını göster
        /// </summary>
        public void ShowInbox()
        {
            var current = _auth.GetCurrentUser();
            if (current == null)
            {
                Console.WriteLine("Gelen kutusunu görmek için giriş yapmalısınız.");
                return;
            }

            var messages = _messageRepo.GetAll();
            bool hasMessage = false;

            foreach (var msg in messages)
            {
                if (msg.RecevierId == current.Id)
                {
                    Console.WriteLine($"Kimden: {msg.SenderId} | İçerik: {msg.Content}");
                    hasMessage = true;
                }
            }

            if (!hasMessage)
                Console.WriteLine("Henüz mesajınız yok.");
        }

        /// <summary>
        /// Cevap gönder
        /// </summary>
        /// <param name="receiverId">alıcı id</param>
        /// <param name="replyText">Dönüş mesajı</param>
        public void Reply(Guid receiverId, string replyText)
        {
            var current = _auth.GetCurrentUser();
            if (current == null)
            {
                Console.WriteLine("Önce giriş yapmalısınız.");
                return;
            }

            var reply = new Message(current.Id, receiverId, replyText);
            _messageRepo.Add(reply);

            Console.WriteLine($"{current.UserName} → Cevap gönderildi.");
        }
    }
}
