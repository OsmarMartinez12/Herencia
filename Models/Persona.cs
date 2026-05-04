using System.ComponentModel.DataAnnotations;

namespace Herencia.Models
{
    public class Persona
    {
        [Required(ErrorMessage = "El nombre es requerido")]
        public string Nombre { get; set; } = string.Empty;
        [Required(ErrorMessage = "El Apellido es requerido")]
        public string Apellido { get; set;} = string.Empty;
        [Required(ErrorMessage = "El Direccion es requerido")]
        public string Direccion { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }

        public int CalculoEdad()
        {

            return 0;
        }

    }
}
