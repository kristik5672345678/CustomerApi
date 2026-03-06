using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Dongauzer.Models
{
    public class JwtSettings
    {
        public const string ISSUER = "DongauzerApi";
        public const string AUDIENCE = "DongauzerClient";
        const string KEY = "Dongauzer_secretsecretsecretkey!1234567"; 
        public const int LIFETIME = 10;
        public static SymmetricSecurityKey GetSymmetricSecurityKey() =>
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(KEY));
    }
}

    