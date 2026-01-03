using System.Security.Cryptography;
using System.Text;
using UserManagementApi.Models;

namespace UserManagementApi.Utils
{
	public static class Utils
	{
		public static string HashPassword(string password)
		{
			using (var sha256 = SHA256.Create())
			{
				var bytes = Encoding.UTF8.GetBytes(password);
				var hash = sha256.ComputeHash(bytes);
				return Convert.ToBase64String(hash);
			}
		}

		public static int GenerateId(List<User> users)
		{
			return (users?.Count ?? 0) + 1;
		}
	}
}
