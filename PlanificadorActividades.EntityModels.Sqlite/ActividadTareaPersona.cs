using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PlanificadorActividades.EntityModels;

public partial class ActividadTareaPersona
{

    /*Definición de claves primarias compuestas. 
    Aquí, la clave primaria no es solo un campo, sino una combinación de los campos "ActividadId" y "TareaId".
    Esto indica que cada relación entre una actividad y una tarea debe ser única y se identificará por ambos campos. */
    [Key]
    [Column(Order = 0)] // Define el orden de la clave primaria compuesta, indicando que "ActividadId" será el primer componente de la clave.
    public int ActividadId { get; set; }

    [Key]
    [Column(Order = 1)] // Orden explícito para claves compuestas
    public int TareaId { get; set; }

    public int? PersonaId { get; set; } // Puede ser null si no hay responsable asignado

    [ForeignKey("ActividadId")]
    [InverseProperty("ActividadTareaPersonas")]
    public virtual Actividad Actividad { get; set; } = null!;

    [ForeignKey("TareaId")]
    [InverseProperty("ActividadTareaPersonas")]
    public virtual Tarea Tarea { get; set; } = null!;

    [ForeignKey("PersonaId")]
    [InverseProperty("ActividadTareaPersonas")]
    public virtual Persona? Persona { get; set; } // Relación opcional con Persona
}
