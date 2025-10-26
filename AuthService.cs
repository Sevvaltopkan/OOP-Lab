using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Example
{
    public class AuthService
    {
        private readonly IRepository<User> _userRepo;

        private User _currentUser;

        public AuthService(IRepository<User> userRepo)
        {
            _userRepo = userRepo;
        }

        /// <summary>
        /// Kullanıcı kaydı oluşturulur
        /// </summary>
        /// <param name="username">kullanıcı giriş adı</param>
        /// <param name="password">kullanıcı şifre</param>
        /// <param name="firstName">kullanıcı adı</param>
        /// <param name="lastName">kullanıcı soyadı</param>
        /// <param name="email">kullanıcı email</param>
        /// <returns>Yeni üye</returns>
        public User Register(string username, string password, string firstName, string lastName, string email)
        {
            var newUser = new User(username, password, firstName, lastName, email);
            _userRepo.Add(newUser);
            return newUser;
        }

        public bool Login(string username, string password)
        {
            var allsers = _userRepo.GetAll();
            var match = allsers.FirstOrDefault(u => u.UserName == username && u.Password == password);
            if (match != null)
            {
                _currentUser = match;
                return true;
            }
            return false;
        }
        public User GetCurrentUser()
        {
            return _currentUser;
        }

        public void Logout()
        {
            _currentUser = null;
        }

       
    }
}
