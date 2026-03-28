using Commerce.Data;
using Commerce.Modules.Orders.Entities;
using Commerce.Security.JWT;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;    

namespace Commerce.Security.Auth
{
    public class AuthService
    {
        private readonly JwtService _jwt;
        private readonly AppDbContext _db;

        public AuthService(JwtService jwt, AppDbContext db)
        {
            _jwt = jwt;
            _db = db;
        }

        public async Task<(string access, string refresh)> Login(string userId, string role, string deviceId, string ip)
        {
            var access = _jwt.GenerateToken(userId, role);

            var refresh = GenerateToken();
            var hash = TokenHasher.Hash(refresh);

            _db.RefreshTokens.Add(new RefreshToken
            {
                TokenHash = hash,
                UserId = userId,
                DeviceId = deviceId,
                IpAddress = ip,
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            });

            await _db.SaveChangesAsync();

            return (access, refresh);
        }
        public static class TokenHasher
        {
            public static string Hash(string token)
            {
                using var sha = SHA256.Create();
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(token));
                return Convert.ToBase64String(bytes);
            }
        }
        public async Task<(string access, string refresh)> Refresh(string token, string deviceId, string ip)
        {
            var hash = TokenHasher.Hash(token);

            var existing = await _db.RefreshTokens
                .FirstOrDefaultAsync(x => x.TokenHash == hash);

            if (existing == null)
                throw new Exception("Invalid token");

            // 🔥 Reuse attack detection
            if (existing.IsRevoked)
            {
                await RevokeAllUserTokens(existing.UserId);
                throw new Exception("Token reuse detected - all sessions revoked");
            }

            if (existing.ExpiresAt < DateTime.UtcNow)
                throw new Exception("Expired");

            if (existing.DeviceId != deviceId)
                throw new Exception("Device mismatch");

            // 🔁 Rotation
            existing.IsRevoked = true;

            var newRefresh = GenerateToken();
            var newHash = TokenHasher.Hash(newRefresh);

            existing.ReplacedByTokenHash = newHash;

            var newAccess = _jwt.GenerateToken(existing.UserId, "User");

            _db.RefreshTokens.Add(new RefreshToken
            {
                TokenHash = newHash,
                UserId = existing.UserId,
                DeviceId = deviceId,
                IpAddress = ip,
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            });

            await _db.SaveChangesAsync();

            return (newAccess, newRefresh);
        }

        private async Task RevokeAllUserTokens(string userId)
        {
            var tokens = _db.RefreshTokens.Where(x => x.UserId == userId);

            await tokens.ForEachAsync(t => t.IsRevoked = true);
        }

        private string GenerateToken()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        }
    }
}