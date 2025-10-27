using _4EC_Seguridad.Models;

namespace _4EC_Seguridad.Repositories
{
    public interface IUserRepository
    {
        Task<User> GetByEmailAddress(string emailAddress);
        Task AddAsync(User user);
    }
}
