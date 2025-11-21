using System.ComponentModel.DataAnnotations;

namespace InventarioBodegaWebAspNetMVC.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        [Required]
        public string Nombre { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        [Required]
        public string PasswordHash { get; set; }
        [Required]
        public string Rol { get; set; } //Admin o Usuario
    }

}
