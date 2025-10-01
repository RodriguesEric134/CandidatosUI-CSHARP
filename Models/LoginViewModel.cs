using System.ComponentModel.DataAnnotations;

namespace CandidatosUI.Models
{
    public class LoginViewModel
    {
        [Required, Display(Name = "Usuário")]
        public string Username { get; set; } = string.Empty;

        [Required, DataType(DataType.Password), Display(Name = "Senha")]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }
}
