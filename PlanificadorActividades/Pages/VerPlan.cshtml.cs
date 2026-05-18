using PlanificadorActividades.EntityModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace PlanificadorActividades.Pages
{

    public class VerPlanModel : PageModel
    {
        private readonly PlanificadorActividadesContext _context;

        public VerPlanModel(PlanificadorActividadesContext context)
        {
            _context = context;
        }

        // Propiedades para almacenar la información que se mostrará en la vista
        public Actividad Actividad { get; set; } = null!;
        public List<ActividadTareaPersona> ActividadTareas { get; set; } = new();
        public List<Tarea> TareasDisponibles { get; set; } = new();
        public List<Persona> PersonasDisponibles { get; set; } = new();
        [BindProperty]
        public string TareaNombre { get; set; } = string.Empty;
        public string MensajeError { get; set; } = string.Empty;

        // 'id' es el parámetro que llega de la URL
        /*
        El parámetro id se captura en el método OnGet, y con ese ID, se puede consultar la base de datos 
        para obtener la información correspondiente a esa actividad.
        */
        public void OnGet(int id)
        {
            // Cargar la actividad con sus tareas y responsables asociados
            Actividad = _context.Actividades
                .Include(a => a.ActividadTareaPersonas)
                    .ThenInclude(atp => atp.Tarea)   // Incluye las tareas asociadas
                .Include(a => a.ActividadTareaPersonas)
                    .ThenInclude(atp => atp.Persona)  // Incluye las personas asociadas a las tareas
                .FirstOrDefault(a => a.ActividadId == id)
                ?? throw new ArgumentException("Acti    vidad no encontrada."); // Si no se encuentra la actividad, se lanza una excepción

            // Obtener las tareas asignadas a la actividad
            ActividadTareas = Actividad.ActividadTareaPersonas.ToList();

            // Obtener las tareas disponibles (no asignadas a la actividad)
            var tareasAsignadasIds = ActividadTareas.Select(atp => atp.TareaId).ToList();
            TareasDisponibles = _context.Tareas
                .Where(t => !tareasAsignadasIds.Contains(t.TareaId))
                .OrderBy(t => t.NombreTarea)
                .ToList();

            // Obtener los responsables disponibles (personas no asignadas a esta actividad)
            var personasAsignadasIds = ActividadTareas
                .Where(atp => atp.PersonaId.HasValue)
                .Select(atp => atp.PersonaId)
                .ToList();

            PersonasDisponibles = _context.Personas
                .Where(p => !personasAsignadasIds.Contains(p.PersonaId))
                .OrderBy(p => p.NombrePersona)
                .ToList();

            // Establecer el año actual en la vista para mostrarlo
            ViewData["year"] = DateTime.Now.Year;
        }


        public IActionResult OnPostAgregarTarea(int id)
        {
            // Buscar la tarea por su nombre
            var tarea = _context.Tareas.FirstOrDefault(t => t.NombreTarea == TareaNombre);
            if (tarea == null)
            {
                // Si la tarea no se encuentra, mostrar mensaje de error
                MensajeError = "Tarea no encontrada.";
                OnGet(id);  // Recargar la página
                return Page();
            }

            // Verificar que la tarea no esté ya asignada a esta actividad
            if (_context.ActividadTareaPersonas.Any(atp => atp.ActividadId == id && atp.TareaId == tarea.TareaId))
            {
                MensajeError = "La tarea ya está asociada a esta actividad.";
                OnGet(id);  // Recargar la página
                return Page();
            }

            // Crear una nueva relación entre la actividad y la tarea
            var nuevaRelacion = new ActividadTareaPersona
            {
                ActividadId = id,
                TareaId = tarea.TareaId
            };

            // Agregar la nueva relación a la base de datos
            _context.ActividadTareaPersonas.Add(nuevaRelacion);
            _context.SaveChanges();

            return RedirectToPage(new { id });  // Redirigir a la misma página para mostrar la actividad actualizada
        }

        // Método para asignar un responsable a una tarea en la actividad
        public IActionResult OnPostAsignarResponsable(int actividadId, int tareaId)
        {
            // Validar si la tarea existe en la actividad
            var actividadTarea = _context.ActividadTareaPersonas
                .Include(atp => atp.Persona)
                .Include(atp => atp.Tarea)
                .FirstOrDefault(atp => atp.ActividadId == actividadId && atp.TareaId == tareaId);

            if (actividadTarea == null)
            {
                MensajeError = "No se encontró la relación entre la tarea y la actividad.";
                OnGet(actividadId);  // Recargar la página
                return Page();
            }

            // Validar si la tarea ya tiene un responsable asignado
            if (actividadTarea.PersonaId != null)
            {
                MensajeError = "La tarea ya tiene un responsable asignado.";
                OnGet(actividadId);  // Recargar la página
                return Page();
            }

            // Obtener los responsables disponibles en memoria (sin restricciones)
            var responsablesDisponibles = _context.Personas
                .Where(p =>
                    !_context.TareaPersonas.Any(tp => tp.PersonaId == p.PersonaId && tp.TareaId == tareaId) // Sin restricciones de tareas
                    && !_context.ActividadTareaPersonas.Any(atp => atp.ActividadId == actividadId && atp.PersonaId == p.PersonaId)) // No asignado aún
                .ToList();  // Traer los resultados a memoria

            if (!responsablesDisponibles.Any())
            {
                MensajeError = "No hay responsables disponibles para esta tarea (debido a restricciones o asignaciones existentes).";
                OnGet(actividadId);  // Recargar la página
                return Page();
            }

            // Selección aleatoria de un responsable disponible
            var responsableSeleccionado = responsablesDisponibles
                .OrderBy(r => Guid.NewGuid())  // Selección aleatoria
                .FirstOrDefault();

            // Asignar el responsable seleccionado a la tarea
            actividadTarea.PersonaId = responsableSeleccionado!.PersonaId;

            _context.SaveChanges();  // Guardar los cambios en la base de datos

            return RedirectToPage(new { id = actividadId });  // Redirigir a la página actualizada
        }

        // Método para eliminar una tarea de la actividad
        public IActionResult OnPostEliminarTarea(int actividadId, int tareaId)
        {
            // Verificar si la tarea está asociada a la actividad
            var relacion = _context.ActividadTareaPersonas
                .FirstOrDefault(atp => atp.ActividadId == actividadId && atp.TareaId == tareaId);

            if (relacion == null)
            {
                MensajeError = "No se encontró la tarea en esta actividad.";
                return RedirectToPage(new { id = actividadId });
            }

            // Eliminar la relación entre la actividad y la tarea
            _context.ActividadTareaPersonas.Remove(relacion);
            _context.SaveChanges();  // Guardar los cambios en la base de datos

            return RedirectToPage(new { id = actividadId });  // Redirigir a la página actualizada
        }
    }
}
