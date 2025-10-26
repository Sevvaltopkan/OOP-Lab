namespace Example
{
    public class User : BaseClass
    {
        private string _username = string.Empty;
        private string _password = string.Empty;
        private string _firstName = string.Empty;
        private string _lastName = string.Empty;
        private string _email = string.Empty;

        public User(string username, string password, string firstName, string lastName, string email) : base()
        {
            UserName = username;
            Password = password;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
        }


        // Username bos gecilemez, 3 ile 20 karakter arasinda olabilir
        public string UserName
        {
            get => _username;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    value = "username";
                if (value.Length > 20)
                    value = value.Substring(0, 20);
                while (value.Length < 3)
                    value = "*" + value;
                _username = value;   
            }
        }

        // Password en az 8 karakter uzunlugunda olmalidir. Assagi bir durumda herhangi bir karakter ile doldurunuz.
        public string Password
        {
            get => _password;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    value = "password";
                while (value.Length < 8)
                    value = "*" + value;
                _password = value;

            }
        }

        //Bos gecilemez 
        public string Email
        {
            get => _email;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    value = "user@email.com";
                _email = value;
            }
        }

        //Yalnıxca okuma yapar
        public string EmailConfirm => _email;
        
        //Boş geçilemez
        public string FirstName
        {
            get => _firstName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    value = "firstname";
                _firstName = value;
            }
        }

        //Boş geçilemez
        public string LastName
        {
            get => _lastName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    value = "lastname";
                _lastName = value;
            }
        }

        public override string ToString()
        {
            return $"[{Id}] {FirstName}-{LastName}-{UserName}-{Email}-{CreatedDate}";
        }


    }
    
}
