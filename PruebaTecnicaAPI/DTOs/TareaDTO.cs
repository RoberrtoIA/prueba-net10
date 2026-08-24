namespace PruebaTecnicaAPI.DTOs
{
    /// <summary>
    /// Objeto que mapea la respuesta del cuerpo de una Tarea
    /// </summary>
    public class TareaDTO
    {
        /// <example>1</example>
        public int Id { get; set; }
        /// <example>Ordenamiento</example>
        public string Titulo { get; set; } = string.Empty;
        /// <example>False</example>
        public bool IsCompletada { get; set; }
        /// <example>1</example>
        public int UsuarioId { get; set; }
    }
}
