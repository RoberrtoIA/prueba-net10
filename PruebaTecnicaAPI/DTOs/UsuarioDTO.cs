namespace PruebaTecnicaAPI.DTOs
{
    /// <summary>
    /// Objeto que mapea la respuesta del cuerpo de Usuario
    /// </summary>
    public class UsuarioDTO
    {
        /// <example>1</example>
        public int Id { get; set; }
        /// <example>Edgar Vivar</example>
        public string Nombre { get; set; } = string.Empty;
        /// <example>edgar.ejemplo@gmail.com</example>
        public string Correo { get; set; } = string.Empty;
    }
}
