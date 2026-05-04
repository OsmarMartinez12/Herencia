using System.Diagnostics.Contracts;

namespace Herencia.Models
{
    public class Administrativo: Persona

    {
        public string Profesion { get; set; } = string.Empty;
        public string Igss { get; set; } = string.Empty;
    }
}
