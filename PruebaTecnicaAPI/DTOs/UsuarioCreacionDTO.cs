namespace PruebaTecnicaAPI.DTOs
{
    /// <summary>
    /// Objeto que mapea la respuesta del cuerpo de Usuario creado
    /// </summary>
    public class UsuarioCreacionDTO
    {
        /// <example>Luis Fernando</example>
        public string Nombre { get; set; } = string.Empty;
        /// <example>luis.fernando@ejemplo.com</example>
        public string Correo { get; set; } = string.Empty;
    }
}
