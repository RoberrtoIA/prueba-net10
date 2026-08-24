using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PruebaTecnicaAPI.Data;
using PruebaTecnicaAPI.DTOs;
using PruebaTecnicaAPI.Models;

namespace PruebaTecnicaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TareasController : Controller
    {

        private readonly AppDbContext _context;

        public TareasController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Tareas
        /// <summary>
        /// Obtiene la lista completa de todas las tareas registradas.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<TareaDTO>>> GetTareas()
        {
            return await _context.Tareas
                .Select(t => new TareaDTO
                {
                    Id = t.Id,
                    Titulo = t.Titulo,
                    IsCompletada = t.IsCompletada,
                    UsuarioId = t.UsuarioId
                })
                .ToListAsync();
        }

        // GET: api/Tareas/5
        /// <summary>
        /// Obtiene una tarea específica utilizando su identificador único.
        /// </summary>
        /// <param name="id">El identificador de la tarea a buscar.</param>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorRespuestaDTO), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TareaDTO>> GetTarea(int id)
        {
            var tarea = await _context.Tareas.FindAsync(id);

            if (tarea == null)
            {
                return NotFound("Tarea no encontrada.");
            }

            return new TareaDTO
            {
                Id = tarea.Id,
                Titulo = tarea.Titulo,
                IsCompletada = tarea.IsCompletada,
                UsuarioId = tarea.UsuarioId
            };
        }

        // POST: api/Tareas
        /// <summary>
        /// Crea una nueva tarea asignada a un usuario existente.
        /// </summary>
        /// <param name="tareaDTO">Los datos de la tarea a crear (Título, Estado y UsuarioId).</param>
        [HttpPost]
        [ProducesResponseType(typeof(TareaDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ErrorRespuestaDTO), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TareaDTO>> PostTarea(TareaCreacionDTO tareaDTO)
        {
            // Validamos que el usuario al que se le quiere asignar la tarea realmente exista
            var usuarioExiste = await _context.Usuarios.AnyAsync(u => u.Id == tareaDTO.UsuarioId);
            if (!usuarioExiste)
            {
                return BadRequest("El UsuarioId especificado no existe.");
            }

            var tarea = new Tarea
            {
                Titulo = tareaDTO.Titulo,
                IsCompletada = tareaDTO.IsCompletada,
                UsuarioId = tareaDTO.UsuarioId
            };

            _context.Tareas.Add(tarea);
            await _context.SaveChangesAsync();

            var tareaRespuesta = new TareaDTO
            {
                Id = tarea.Id,
                Titulo = tarea.Titulo,
                IsCompletada = tarea.IsCompletada,
                UsuarioId = tarea.UsuarioId
            };

            return CreatedAtAction(nameof(GetTarea), new { id = tarea.Id }, tareaRespuesta);
        }

        // PUT: api/Tareas/5
        /// <summary>
        /// Actualiza la información de una tarea existente.
        /// </summary>
        /// <param name="id">El identificador de la tarea a actualizar.</param>
        /// <param name="tareaDTO">Los nuevos datos de la tarea.</param>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ErrorRespuestaDTO), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorRespuestaDTO), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> PutTarea(int id, TareaCreacionDTO tareaDTO)
        {
            var tarea = await _context.Tareas.FindAsync(id);
            if (tarea == null)
            {
                return NotFound("La tarea no existe.");
            }

            var usuarioExiste = await _context.Usuarios.AnyAsync(u => u.Id == tareaDTO.UsuarioId);
            if (!usuarioExiste)
            {
                return BadRequest("El UsuarioId especificado no existe.");
            }

            tarea.Titulo = tareaDTO.Titulo;
            tarea.IsCompletada = tareaDTO.IsCompletada;
            tarea.UsuarioId = tareaDTO.UsuarioId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Tareas/5
        /// <summary>
        /// Elimina permanentemente una tarea de la base de datos.
        /// </summary>
        /// <param name="id">El identificador de la tarea a eliminar.</param>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ErrorRespuestaDTO), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteTarea(int id)
        {
            var tarea = await _context.Tareas.FindAsync(id);
            if (tarea == null)
            {
                return NotFound("Tarea no encontrada.");
            }

            _context.Tareas.Remove(tarea);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
