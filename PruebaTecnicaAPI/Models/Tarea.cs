using System.Text.Json.Serialization;

namespace PruebaTecnicaAPI.Models
{
    public class Tarea
    {
        // Identificador único de la tarea
        public int Id { get; set; }

        // Título de la tarea
        public string Titulo { get; set; } = string.Empty;

        // Estado de la tarea (true = completada, false = no completada)
        public bool IsCompletada { get; set; } = false;

        // Clave Foránea que relaciona esta tarea con un usuario específico
        public int UsuarioId { get; set; }

        // Esto es para evitar llamada circular al serializar el objeto, ya que Usuario tiene una colección de Tareas y Tarea tiene un Usuario.
        [JsonIgnore]
        public Usuario? Usuario { get; set; }
    }
}
