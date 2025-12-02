using System.ComponentModel.DataAnnotations;

namespace Ejercicio_3._1.Models
{
    public class UsuarioModel
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El email es obligatorio.")]
        [EmailAddress(ErrorMessage = "El email no tiene un formato válido.")]
        public string Email { get; set; }
    }
}