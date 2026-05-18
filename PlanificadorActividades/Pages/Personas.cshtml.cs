using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PlanificadorActividades.EntityModels;

namespace PlanificadorActividades.Pages;

public class PersonasModel : PageModel
{
    private readonly PlanificadorActividadesContext _context;

    public PersonasModel(PlanificadorActividadesContext context)
    {
        _context = context;
    }

    // Lista de personas y sus restricciones
    public List<Persona> Personas { get; set; } = new();
    public Dictionary<int, List<Tarea>> Restricciones { get; set; } = new();

    // Propiedad vinculada para agregar una persona
    [BindProperty]
    public string NombrePersona { get; set; } = string.Empty;

    // Mensaje de error para mostrar en la página
    public string MensajeError { get; set; } = string.Empty;

    public void OnGet()
    {
        // Carga la lista de personas ordenadas alfabéticamente
        Personas = _context.Personas
            .OrderBy(p => p.NombrePersona)
            .ToList();

        // Carga las restricciones asociadas a cada persona
        Restricciones = _context.Personas
            .ToDictionary(
                p => p.PersonaId,
                p => _context.TareaPersonas
                    .Where(tp => tp.PersonaId == p.PersonaId)
                    .Select(tp => tp.Tarea)
                    .ToList()
            );

        // Añade el año actual a ViewData
        ViewData["year"] = DateTime.Now.Year;
    }

    public IActionResult OnPostAgregarPersona()
    {
        // Validación: nombre vacío
        if (string.IsNullOrWhiteSpace(NombrePersona))
        {
            MensajeError = "El nombre de la persona no puede estar vacío.";
            CargarPersonas();
            return Page();
        }

        try
        {
            // Validación: nombre duplicado (ignorando mayúsculas y minúsculas)
            bool personaExiste = _context.Personas
                .Any(p => p.NombrePersona.ToLower() == NombrePersona.ToLower());

            if (personaExiste)
            {
                MensajeError = "Ya existe una persona con ese nombre.";
                CargarPersonas();
                return Page();
            }

            // Agregar la nueva persona a la base de datos
            _context.Personas.Add(new Persona { NombrePersona = NombrePersona });
            _context.SaveChanges();

            return RedirectToPage("Personas"); // Redirige para evitar reenvíos
        }
        catch (Exception ex)
        {
            MensajeError = $"Ocurrió un error al agregar la persona: {ex.Message}";
            CargarPersonas();
            return Page();
        }
    }

    public IActionResult OnPostEliminarPersona(int id)
    {
        var persona = _context.Personas.Find(id);
        if (persona == null)
        {
            MensajeError = "La persona no existe.";
            OnGet(); // Recarga los datos para mostrar la lista actualizada
            return Page();
        }

        // Validación: verificar si la persona está asignada a actividades
        if (_context.ActividadTareaPersonas.Any(atp => atp.PersonaId == id))
        {
            MensajeError = "No se puede eliminar la persona porque está asignada como responsable en actividades.";
            OnGet();
            return Page();
        }

        // Eliminar la persona
        _context.Personas.Remove(persona);
        _context.SaveChanges();

        return RedirectToPage("Personas");
    }

    public IActionResult OnGetAñadirRestriccion(int id)
    {
        // Redirige a la página de restricciones, pasando el ID de la persona
        return RedirectToPage("Restricciones", new { id });
    }

    private void CargarPersonas()
    {
        // Carga las personas desde la base de datos
        Personas = _context.Personas
            .OrderBy(p => p.NombrePersona)
            .ToList();

        // Carga las restricciones asociadas
        Restricciones = _context.Personas
            .ToDictionary(
                p => p.PersonaId,
                p => _context.TareaPersonas
                    .Where(tp => tp.PersonaId == p.PersonaId)
                    .Select(tp => tp.Tarea)
                    .ToList()
            );
    }
}

