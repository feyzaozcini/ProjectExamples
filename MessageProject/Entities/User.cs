namespace MessageProject.Entities
{
    public class User
    {
        public Guid Id { get; } //Sadece okunabilir

        private string _firstName;
        private string _lastName;
        private string _email;
        private string _username;
        private string _password;

        public string FullName => $"{FirstName} {LastName}";

        public User(string firstName, string lastName, string email, string username, string password)
        {
            Id = Guid.NewGuid();
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Username = username;
            Password = password;
        }

        public string Password
        {
            get { return _password; }
            set
            {
                //en az 8 karakter olmalı eksik ise rastgele doldurlsun
                if (value.Length < 8)
                    value = value.PadRight(8, '#');
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentNullException("Password");
                _password = value;
            }
        }

        public string Username
        {
            get { return _username; }
            set
            {
                //3 ile 20 karakter arası olmalı fazla ise kırpılsın, eksik ise sol tarf * ile doldurulsun
                if (value.Length < 3)
                    value = value.PadLeft(3, '*');

                if (value.Length > 20)
                    value = value.Remove(20);

                if (string.IsNullOrEmpty(value))
                    throw new ArgumentNullException("Username");
                _username = value;
            }
        }

        public string Email
        {
            get { return _email; }
            set
            {
                // Email formatı kontrolü
                if (!System.Text.RegularExpressions.Regex.IsMatch(
                        value,
                        @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    throw new FormatException("Geçersiz email adresi formatı! (örnek: kullanici@domain.com)");
                }
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentNullException("Email");
                _email = value;
            }
        }

        public string LastName
        {
            get { return _lastName; }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentNullException("LastName");
                _lastName = value;
            }
        }

        public string FirstName
        {
            get { return _firstName; }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentNullException("FirstName");
                _firstName = value;
            }
        }

        //EmailConfirm : Sadece okunabilir olsun.Email ile ayni degeri dondursun.
        public string EmailConfirm => Email;

    }
}
