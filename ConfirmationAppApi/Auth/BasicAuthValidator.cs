using System.Security.Cryptography;
using System.Text;

namespace ConfirmationAppApi.Auth
{
    public static class BasicAuthValidator
    {
        public static bool Validate(
            string authorizationHeader,
            string expectedUser,
            string expectedPasswordHash)
        {
            if (string.IsNullOrWhiteSpace(authorizationHeader))
                return false;

            if (!authorizationHeader.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
                return false;

            var encoded = authorizationHeader["Basic ".Length..].Trim();

            string decoded;
            try
            {
                decoded = Encoding.UTF8.GetString(Convert.FromBase64String(encoded));
            }
            catch
            {
                return false;
            }

            var parts = decoded.Split(':', 2);
            if (parts.Length != 2)
                return false;

            var username = parts[0];
            var password = parts[1];

            if (!string.Equals(username, expectedUser, StringComparison.Ordinal))
                return false;

            var passwordHash = ComputeSha256(password);

            return string.Equals(passwordHash, expectedPasswordHash, StringComparison.OrdinalIgnoreCase);
        }

        private static string ComputeSha256(string value)
        {
            var bytes = Encoding.UTF8.GetBytes(value);
            var hash = SHA256.HashData(bytes);
            return Convert.ToHexString(hash).ToLowerInvariant();
        }
    }
}
