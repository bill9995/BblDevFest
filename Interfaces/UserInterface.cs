using BblDevFest.Models;

namespace BblDevFest.Interfaces
{
    public interface IUserService
    {
        List<User> GetAllUsers();
        User? GetUserById(long id);
        User CreateUser(User user);
        User? UpdateUser(long id, User updatedUser);
        bool DeleteUser(long id);
    }
}
