
using System.Security.Cryptography;
using System.Text;

namespace SaaS.Api.Utils;

public static class PasswordHasher
{
    public static string Hash(string password, int iter = 100_000)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iter, HashAlgorithmName.SHA256);
        var hash = pbkdf2.GetBytes(32);
        return $"{iter}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }
    public static bool Verify(string password, string encoded)
    {
        var parts = encoded.Split('.');
        if (parts.Length != 3) return false;
        int iter = int.Parse(parts[0]);
        byte[] salt = Convert.FromBase64String(parts[1]);
        byte[] hash = Convert.FromBase64String(parts[2]);
        var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iter, HashAlgorithmName.SHA256);
        var test = pbkdf2.GetBytes(32);
        return CryptographicOperations.FixedTimeEquals(hash, test);
    }
}
