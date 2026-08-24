using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PruebaTecnicaAPI.Data;
using PruebaTecnicaAPI.DTOs;
using PruebaTecnicaAPI.Models;

namespace PruebaTecnicaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : Controller
    {

        private readonly AppDbContext _context;

        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Usuarios (Obtener todos los usuarios)
        /// <summary>
        /// Obtiene la lista completa de todos los usuarios registrados.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<UsuarioDTO>>> GetUsuarios()
        {
            // Transformamos la lista de Usuarios a una lista de UsuarioDTO
            var usuarios = await _context.Usuarios
                .Select(u => new UsuarioDTO
                {
                    Id = u.Id,
                    Nombre = u.Nombre,
                    Correo = u.Correo
                })
                .ToListAsync();

            return usuarios;
        }

        // GET: api/Usuarios/5 (Obtener un usuario por Id)
        /// <summary>
        /// Obtiene un usuario específico utilizando su identificador único.
        /// </summary>
        /// <param name="id">El identificador del usuario a buscar.</param>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UsuarioDTO>> GetUsuario(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario == null)
            {
                return NotFound("Usuario no encontrado.");
            }

            // Transformamos el Usuario encontrado al formato DTO
            return new UsuarioDTO
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre,
                Correo = usuario.Correo
            };
        }

        // POST: api/Usuarios (Crear un nuevo usuario)
        /// <summary>
        /// Crea un nuevo usuario en la base de datos.
        /// </summary>
        /// <param name="usuarioDTO">Los datos del usuario a crear (Nombre y Correo).</param>
        [HttpPost]
        [ProducesResponseType(typeof(UsuarioDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ErrorRespuestaDTO), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Usuario>> PostUsuario(UsuarioCreacionDTO usuarioDTO)
        {
            // 1. Mapeo: Convertimos el DTO que viene del cliente en el Modelo que va a la Base de Datos
            var usuario = new Usuario
            {
                Nombre = usuarioDTO.Nombre,
                Correo = usuarioDTO.Correo
                // El Id se genera solo en SQL Server y la lista de Tareas inicia vacía por defecto
            };

            // 2. Guardamos en la base de datos
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            // 3. Retornamos el código 201 y el objeto real que se guardó
            var usuarioRespuesta = new UsuarioDTO
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre,
                Correo = usuario.Correo
            };

            return CreatedAtAction(nameof(GetUsuario), new { id = usuario.Id }, usuarioRespuesta);
        }

        // PUT: api/Usuarios/5 (Actualizar un usuario existente)
        /// <summary>
        /// Actualiza la información de un usuario existente.
        /// </summary>
        /// <param name="id">El identificador del usuario a actualizar.</param>
        /// <param name="usuarioDTO">Los nuevos datos del usuario.</param>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ErrorRespuestaDTO), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorRespuestaDTO), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> PutUsuario(int id, UsuarioCreacionDTO usuarioDTO)
        {
            // 1. Buscamos el usuario real en la base de datos
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
            {
                return NotFound("El usuario que intentas actualizar no existe.");
            }

            // 2. Actualizamos solo los campos permitidos
            usuario.Nombre = usuarioDTO.Nombre;
            usuario.Correo = usuarioDTO.Correo;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UsuarioExists(id))
                {
                    return NotFound("El usuario ya no existe en la base de datos.");
                }
                else
                {
                    throw;
                }
            }

            return NoContent(); // 204 No Content es el estándar para un PUT exitoso
        }

        // DELETE: api/Usuarios/5 (Eliminar un usuario)
        /// <summary>
        /// Elimina permanentemente un usuario de la base de datos.
        /// </summary>
        /// <param name="id">El identificador del usuario a eliminar.</param>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteUsuario(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
            {
                return NotFound("Usuario no encontrado.");
            }

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool UsuarioExists(int id)
        {
            return _context.Usuarios.Any(e => e.Id == id);
        }
    }
}
