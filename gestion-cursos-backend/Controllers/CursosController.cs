using Microsoft.AspNetCore.Mvc;
using GestionCursosApi.Models;
using GestionCursosApi.Services;

namespace GestionCursosApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CursosController : ControllerBase
    {
        private readonly CursoService _cursoService;

        public CursosController(CursoService cursoService)
        {
            _cursoService = cursoService;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_cursoService.ObtenerTodos());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var curso = _cursoService.ObtenerPorId(id);
            if (curso == null) return NotFound();
            return Ok(curso);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Curso nuevoCurso)
        {
            var cursoCreado = _cursoService.Agregar(nuevoCurso);
            return Created("", cursoCreado);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Curso cursoActualizado)
        {
            var curso = _cursoService.Actualizar(id, cursoActualizado);
            if (curso == null) return NotFound();
            return Ok(curso);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var eliminado = _cursoService.Eliminar(id);
            if (!eliminado) return NotFound();
            return Ok(new { mensaje = "Curso eliminado correctamente" });
        }
    }
}
