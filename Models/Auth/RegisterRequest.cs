using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Dongauzer.Models.Auth
{
    public class RegisterRequest
    {
        [Required(ErrorMessage = "Не указано имя пользователя")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Не указан адрес электронной почты")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Не указан пароль")]
        public string Password { get; set; } = "";

        public string? Address { get; set; }

        [JsonPropertyName("is_active")]
        public bool IsActive { get; set; } = true;
    }
}