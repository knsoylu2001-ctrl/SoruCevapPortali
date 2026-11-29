using SoruCevapPortali.Models;

namespace SoruCevapPortali.Repositories
{
    public class UserRepository : GenericRepository<User>
    {
        public UserRepository(AppDbContext context) : base(context) { }

        public User? ValidateUser(string username, string password)
        {
            return _context.Users.FirstOrDefault(u =>
                u.Username == username && u.Password == password && u.IsActive);
        }
    }
}
