using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PlanificadorActividades.EntityModels;

[Index("Fecha", Name = "FechaIndex")]
// Define un índice para la columna "Fecha", lo que mejora el rendimiento de las búsquedas basadas en la fecha
public partial class Actividad
{
    [Key]
    public int ActividadId { get; set; }

    [Required]
    [StringLength(100)]
    public string NombreActividad { get; set; } = null!;

    [Column(TypeName = "date")]
    [Required]
    public DateTime Fecha { get; set; }

    //// Relación inversa con la tabla "ActividadTareaPersona".
    // Indica que una actividad puede tener múltiples asociaciones con tareas y personas

    [InverseProperty("Actividad")]
    public virtual ICollection<ActividadTareaPersona> ActividadTareaPersonas { get; set; } = new List<ActividadTareaPersona>();

     // Relación no mapeada con la tabla "Persona".
    // Esto se usa para asociar personas de manera lógica, pero no se refleja directamente en la base de datos
        [NotMapped]
        public virtual ICollection<Persona> Personas { get; set; } = new List<Persona>();
}
