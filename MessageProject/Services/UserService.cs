using MessageProject.Entities;
using MessageProject.Repositories;

namespace MessageProject.Services
{
    public class UserService<T> : IUserRepository<T> where T : User
    {
        private static readonly List<T> _users = new List<T>();
        private static T? _currentUser;

        public void RegisterUser(T user) => _users.Add(user);

        public T? GetLoggedInUser() => _currentUser;

        public string LoginUser(string username, string password)
        {
            var user = _users.FirstOrDefault(u => u.Username == username && u.Password == password);
            if (user != null)
            {
                _currentUser = user;
                return $"Welcome, {user.FullName}!";
            }
            else
            {
                return "Invalid username or password.";
            }
        }

        public void Update(T entity)
        {
            var user = _users.FirstOrDefault(u => u.Id == entity.Id);

            if (user != null)
            {
                _users.Remove(user);
                _users.Add(entity);
            }
            else
            {
                throw new Exception("User not found.");
            }
        }

        public T GetUserById(Guid id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user != null)
            {
                return user;
            }
            else
            {
                throw new Exception("User not found.");
            }
        }
        public List<T> GetAllUsers()
        {
            return _users;
        }

        public string Logout()
        {
            if (_currentUser != null)
            {
                _currentUser = null;
                return "User logged out successfully.";
            }
            else
            {
                throw new Exception("No user is currently logged in.");
            }
        }
    }
}
