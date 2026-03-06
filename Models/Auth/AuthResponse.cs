namespace Dongauzer.Models.Auth
{
    using Dongauzer.Models.AppUserDto;
    public class AuthResponse
    {
        public string Token { get; set; }

        public AppUserDto User { get; set; }
    }
}