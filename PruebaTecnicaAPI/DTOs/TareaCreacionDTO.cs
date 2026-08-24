namespace PruebaTecnicaAPI.DTOs
{
    /// <summary>
    /// Objeto que mapea la respuesta del cuerpo de una Tarea creada
    /// </summary>
    public class TareaCreacionDTO
    {
        /// <example>Ordenamiento</example>
        public string Titulo { get; set; } = string.Empty;
        /// <example>false</example>
        public bool IsCompletada { get; set; }
        /// <example>1</example>
        public int UsuarioId { get; set; }
    }
}
