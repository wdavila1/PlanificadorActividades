using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlanificadorActividades.EntityModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PlanificadorActividades.Pages
{
   
    public class ActividadesModel : PageModel
    {
        private readonly PlanificadorActividadesContext _context;

        // Constructor que recibe el contexto de base de datos
        public ActividadesModel(PlanificadorActividadesContext context)
        {
            _context = context;
        }

        // Lista de actividades que se utilizará en la vista para mostrar las actividades
        public List<Actividad> Actividades { get; set; } = new List<Actividad>();

        
        [BindProperty] // Propiedad con la que se enlaza el formulario de filtro en la vista
        public DateTime? FechaFiltro { get; set; } 

        // Método que se ejecuta cuando la página es solicitada con una solicitud GET
        public void OnGet()
        {
            // Carga todas las actividades sin ningún filtro aplicado
            CargarActividades(null);

            // Guarda el año actual en ViewData para mostrarlo en la vista
            ViewData["year"] = DateTime.Now.Year;
        }

        // Método que se ejecuta cuando se envía el formulario de filtro
        public IActionResult OnPostFiltrarActividades()
        {
            // Verifica si la fecha de filtro ha sido ingresada
            if (FechaFiltro.HasValue)
            {
                // Elimina la parte de la hora y solo compara la fecha
                var fechaFiltroSinHora = FechaFiltro.Value.Date;  // Accede a la fecha del Nullable

                // Filtra las actividades que sean igual a la fecha seleccionada o posteriores
                Actividades = _context.Actividades
                    .Where(a => a.Fecha.Date >= fechaFiltroSinHora)  // Compara solo las fechas
                    .OrderByDescending(a => a.Fecha)  // Ordena de mayor a menor fecha
                    .ToList();
            }
            else
            {
                // Si no se ha seleccionado fecha, muestra todas las actividades
                Actividades = _context.Actividades
                    .OrderByDescending(a => a.Fecha)  // Ordena de mayor a menor fecha
                    .ToList();
            }

            return Page();  // Regresa a la misma página para actualizar el contenido
        }

        public IActionResult OnPostAgregarActividad(string NombreActividad, DateTime FechaActividad)
        {
            // Verifica si el nombre de la actividad y la fecha no están vacíos
            if (!string.IsNullOrWhiteSpace(NombreActividad) && FechaActividad != default)
            {
                // Crea una nueva actividad
                var nuevaActividad = new Actividad
                {
                    NombreActividad = NombreActividad,
                    Fecha = FechaActividad
                };

                // Añade la actividad a la base de datos
                _context.Actividades.Add(nuevaActividad);
                _context.SaveChanges();  // Guarda los cambios en la base de datos
            }

            // Redirige a la misma página para recargar las actividades
            return RedirectToPage();
        }

        // Método para eliminar una actividad
        public IActionResult OnPostEliminarActividad(int actividadId)
        {
            // Busca la actividad por su ID
            var actividad = _context.Actividades.Find(actividadId);

            // Si la actividad existe, la elimina de la base de datos
            if (actividad != null)
            {
                _context.Actividades.Remove(actividad);
                _context.SaveChanges();  // Guarda los cambios en la base de datos
            }

            // Redirige a la misma página para recargar las actividades
            return RedirectToPage();
        }

        // Método privado para cargar actividades, con o sin filtro de fecha
        private void CargarActividades(DateTime? filtroFecha)
        {
            // Consulta las actividades, inicialmente sin filtro
            var query = _context.Actividades.AsQueryable();

            // Si se ha proporcionado una fecha de filtro, se aplica a la consulta
            if (filtroFecha.HasValue)
            {
                query = query.Where(a => a.Fecha >= filtroFecha.Value);  // Filtra las actividades posteriores a la fecha proporcionada
            }

            // Ordena las actividades de mayor a menor por fecha
            Actividades = query.OrderByDescending(a => a.Fecha).ToList();
        }

    }
}




