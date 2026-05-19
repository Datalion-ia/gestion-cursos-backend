using GestionCursosApi.Models;

namespace GestionCursosApi.Services
{
    public class CursoService
    {
        private readonly List<Curso> cursos = new()
        {
            new Curso { Id = 1, Nombre = "Desarrollo Web Avanzado", Docente = "Joel Barba", Activo = true },
            new Curso { Id = 2, Nombre = "Base de Datos", Docente = "María López", Activo = true },
            new Curso { Id = 3, Nombre = "Programación Móvil", Docente = "Carlos Mora", Activo = false }
        };

        public List<Curso> ObtenerTodos()
        {
            return cursos;
        }

        public Curso? ObtenerPorId(int id)
        {
            return cursos.FirstOrDefault(c => c.Id == id);
        }

        public Curso Agregar(Curso nuevoCurso)
        {
            nuevoCurso.Id = cursos.Count + 1;
            cursos.Add(nuevoCurso);
            return nuevoCurso;
        }

        public Curso? Actualizar(int id, Curso cursoActualizado)
        {
            var curso = cursos.FirstOrDefault(c => c.Id == id);
            if (curso == null) return null;

            curso.Nombre = cursoActualizado.Nombre;
            curso.Docente = cursoActualizado.Docente;
            curso.Activo = cursoActualizado.Activo;

            return curso;
        }

        public bool Eliminar(int id)
        {
            var curso = cursos.FirstOrDefault(c => c.Id == id);
            if (curso == null) return false;

            cursos.Remove(curso);
            return true;
        }
    }
}
