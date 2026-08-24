namespace PruebaTecnicaAPI.Models
{
    public class Usuario
    {
        // Identificador único del usuario
        public int Id { get; set; }

        // Nombre del usuario
        public string Nombre { get; set; } = string.Empty;

        // Correo electrónico del usuario
        public string Correo { get; set; } = string.Empty;

        // Relación de uno a muchos: Un usuario puede tener varias tareas
        public ICollection<Tarea> Tareas { get; set; } = new List<Tarea>();
    }
}
