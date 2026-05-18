using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlanificadorActividades.EntityModels;
using System.Linq;

namespace PlanificadorActividades.Pages;

public class RestriccionesModel : PageModel
{
    private readonly PlanificadorActividadesContext _context;

    public RestriccionesModel(PlanificadorActividadesContext context)
    {
        _context = context;
    }

    public Persona Persona { get; set; } = null!;
    public List<Tarea> TareasRestringidas { get; set; } = new();
    public List<Tarea> TareasDisponibles { get; set; } = new();
    public string MensajeError { get; set; } = string.Empty;

    [BindProperty]
    public int TareaId { get; set; }

    public void OnGet(int id)
    {
        // Cargar la persona
        Persona = _context.Personas.Find(id) ?? throw new ArgumentException("Persona no encontrada.");

        // Obtener tareas restringidas
        TareasRestringidas = _context.TareaPersonas
            .Where(tp => tp.PersonaId == id)
            .Select(tp => tp.Tarea)
            .ToList();

        // Obtener tareas disponibles
        var tareasRestringidasIds = TareasRestringidas.Select(tr => tr.TareaId).ToList();
        TareasDisponibles = _context.Tareas
            .Where(t => !tareasRestringidasIds.Contains(t.TareaId))
            .OrderBy(t => t.NombreTarea)
            .ToList();

        ViewData["year"] = DateTime.Now.Year;
    }

    public IActionResult OnPostAgregarRestriccion(int id)
    {
        // Verificar si hay tareas disponibles para restringir a esta persona
        // Filtramos las tareas disponibles para esa persona en específico
        var tareasRestringidasIds = _context.TareaPersonas
            .Where(tp => tp.PersonaId == id)
            .Select(tp => tp.TareaId)
            .ToList();

        TareasDisponibles = _context.Tareas
            .Where(t => !tareasRestringidasIds.Contains(t.TareaId))
            .OrderBy(t => t.NombreTarea)
            .ToList();

        // Verificar si no hay tareas disponibles
        if (TareasDisponibles.Count == 0)
        {
            MensajeError = "No hay más tareas disponibles para asignar como restricción a esta persona.";
            OnGet(id); // Recargar los datos para mostrar en la página
            return Page();
        }

        // Verificar si se ha seleccionado una tarea válida
        if (TareaId == 0)
        {
            MensajeError = "Debe seleccionar una tarea para agregar la restricción.";
            OnGet(id); // Recargar los datos para mostrar en la página
            return Page();
        }

        // Verificar si la tarea ya está restringida para esta persona
        if (_context.TareaPersonas.Any(tp => tp.PersonaId == id && tp.TareaId == TareaId))
        {
            MensajeError = "La tarea ya está restringida para esta persona.";
            OnGet(id); // Recargar los datos para mostrar en la página
            return Page();
        }

        try
        {
            // Agregar la nueva restricción
            var tareaPersona = new TareaPersona
            {
                PersonaId = id,
                TareaId = TareaId
            };

            _context.TareaPersonas.Add(tareaPersona);
            _context.SaveChanges(); // Guardar cambios en la base de datos

            return RedirectToPage("/Restricciones", new { id }); // Redirigir a la misma página con el parámetro id
        }
        catch (Exception ex)
        {
            // Capturar cualquier excepción y mostrar un mensaje de error
            MensajeError = $"Error al agregar la restricción: {ex.Message}";
            OnGet(id); // Recargar datos para mostrar en la página
            return Page();
        }
    }



    public IActionResult OnPostEliminarRestriccion(int id, int tareaId)
    {
        var restriccion = _context.TareaPersonas
            .FirstOrDefault(tp => tp.PersonaId == id && tp.TareaId == tareaId);

        if (restriccion == null)
        {
            MensajeError = "La restricción no existe.";
            OnGet(id); // Recargar datos para mostrar en la página.
            return Page();
        }

        _context.TareaPersonas.Remove(restriccion);
        _context.SaveChanges();
        return RedirectToPage("/Restricciones", new { id }); // Redirigir a la misma página con el parámetro id.
    }


}