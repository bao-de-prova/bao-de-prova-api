using BaoProvaAPI.Models;
using BaoProvaAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BaoProvaAPI.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _db;

        public UserService(AppDbContext db){
            _db = db;
        }

        public User? GetUserById(int id)
        {
            return _db.Users.FirstOrDefault (u => u.Id == id);
        }

        public User? GetUserByEmail(string email)
        {
            return _db.Users.FirstOrDefault(
                u => u.Email.ToLower() == email.ToLower());
        }

        public User CreateUser(User user)
        {
            user.CreatedAt = DateTime.Now;
            _db.Users.Add(user);
            _db.SaveChanges();
            return user;
        }

        public bool UserExistsByEmail(string email)
        {
            return _db.Users.Any(u => u.Email.ToLower() == email.ToLower());
        }

        public List<User> GetAllUsers()
        {
            return _db.Users.OrderBy(u => u.Name).ToList();
        }
    }
}
