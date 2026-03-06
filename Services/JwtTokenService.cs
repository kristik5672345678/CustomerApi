using Dongauzer.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Dongauzer.Services
{
    public class JwtTokenService
    {
        public JwtTokenService() { }

        public string GenerateToken(AppUser user)
        {
            var claims = new List<Claim> { new Claim(ClaimTypes.Name, user.Name) };

            var jwt = new JwtSecurityToken(
                issuer: JwtSettings.ISSUER,
                audience: JwtSettings.AUDIENCE,
                claims: claims,
                expires: DateTime.UtcNow.Add(TimeSpan.FromMinutes(JwtSettings.LIFETIME)),
                signingCredentials: new SigningCredentials(JwtSettings.GetSymmetricSecurityKey(), SecurityAlgorithms.HmacSha256));

            return new JwtSecurityTokenHandler().WriteToken(jwt);
        }
    }
}