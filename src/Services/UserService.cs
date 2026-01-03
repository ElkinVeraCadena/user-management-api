using UserManagementApi.Models;
using static UserManagementApi.Utils.Utils;

namespace UserManagementApi.Services
{
    public class UserService
    {
        private readonly UserDbContext _context;

        public UserService(UserDbContext context)
        {
            _context = context;
        }

        public User getUserById(int id)
        {
            try
            {
                var user = _context.Users.FirstOrDefault(u => u.Id == id);
                if (user == null)
                    throw new KeyNotFoundException($"User with ID: {id} not found.");
                return user;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in getUserById: {ex.Message}");
                throw;
            }
        }

        public List<User> getAllUsers()
        {
            try
            {
                return _context.Users.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in getAllUsers: {ex.Message}");
                throw;
            }
        }

        public User createUser(User user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));
            if (string.IsNullOrWhiteSpace(user.Username) || string.IsNullOrWhiteSpace(user.Email) || string.IsNullOrWhiteSpace(user.PasswordHash))
                throw new ArgumentException("Username, Email, and Password are required.");

            try
            {
                user.Id = GenerateId(_context.Users.ToList());
                user.PasswordHash = HashPassword(user.PasswordHash);
                _context.Users.Add(user);
                _context.SaveChanges();
                return user;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in createUser: {ex.Message}");
                throw;
            }
        }

        public User updateUser(int id, User updatedUser)
        {
            if (updatedUser == null)
                throw new ArgumentNullException(nameof(updatedUser));
            try
            {
                var existingUser = _context.Users.FirstOrDefault(u => u.Id == id);
                if (existingUser == null)
                    throw new KeyNotFoundException($"User with ID: {id} not found.");

                existingUser.Username = updatedUser.Username;
                existingUser.Email = updatedUser.Email;

                if (!string.IsNullOrWhiteSpace(updatedUser.PasswordHash) && updatedUser.PasswordHash != existingUser.PasswordHash)
                {
                    existingUser.PasswordHash = HashPassword(updatedUser.PasswordHash);
                }

                _context.SaveChanges();
                return existingUser;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in updateUser: {ex.Message}");
                throw;
            }
        }

        public bool deleteUser(int id)
        {
            try
            {
                var user = _context.Users.FirstOrDefault(u => u.Id == id);
                if (user == null)
                    throw new KeyNotFoundException($"User with ID: {id} not found.");

                _context.Users.Remove(user);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in deleteUser: {ex.Message}");
                return false;
            }
        }
    }
}