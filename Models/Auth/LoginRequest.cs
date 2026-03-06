using System.ComponentModel.DataAnnotations;

namespace Dongauzer.Models.Auth
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "Не указаноа почта пользователя")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Не указан пароль")]
        public string Password { get; set; }
    }
}