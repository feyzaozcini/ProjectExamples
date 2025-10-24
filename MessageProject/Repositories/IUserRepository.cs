using MessageProject.Entities;

namespace MessageProject.Repositories
{
    public interface IUserRepository<T> where T : User
    {
        void RegisterUser(T user);
        string LoginUser(string username, string password);
        string Logout();
        void Update(T entity);
        T GetUserById(Guid id);
        List<T> GetAllUsers();
    }
}
