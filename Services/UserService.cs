using BblDevFest.Datas;
using BblDevFest.Interfaces;
using BblDevFest.Models;

namespace BblDevFest.Services
{
    public class UserService : IUserService
    {
        public List<User> GetAllUsers()
        {
            return UserData.Users;
        }

        public User? GetUserById(long id)
        {
            return UserData.Users.FirstOrDefault(u => u.Id == id);
        }

        public User CreateUser(User user)
        {
            long newId = UserData.Users.Any() ? UserData.Users.Max(u => u.Id) + 1 : 1;
            user.Id = newId;
            UserData.Users.Add(user);
            return user;
        }

        public User? UpdateUser(long id, User updatedUser)
        {
            var existingUser = GetUserById(id);
            if (existingUser == null) return null;
            existingUser.Name = updatedUser.Name;
            existingUser.Username = updatedUser.Username;
            existingUser.Email = updatedUser.Email;
            existingUser.Phone = updatedUser.Phone;
            existingUser.Website = updatedUser.Website;
            return existingUser;
        }

        public bool DeleteUser(long id)
        {
            var user = GetUserById(id);
            if (user == null) return false;
            UserData.Users.Remove(user);
            return true;
        }
    }
}
