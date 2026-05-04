namespace Herencia.Models
{
    // La clase Alumno hereda de la clase Persona, lo que significa que tiene acceso a todas las propiedades y métodos de Persona
    public class Alumno : Persona
    {
        public string Carnet { get; set; } = string.Empty;

        List<int> notas = new List<int>();
    }
}
