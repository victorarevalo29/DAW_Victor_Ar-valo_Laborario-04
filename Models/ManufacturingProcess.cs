using System.ComponentModel.DataAnnotations;

namespace DAW_Victor_Arévalo_Laborario_04.Models;

public class ManufacturingProcess
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del proceso es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    [Display(Name = "Nombre del Proceso")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "La descripción no puede superar los 500 caracteres.")]
    [Display(Name = "Descripción")]
    public string? Description { get; set; }

    [Display(Name = "Duración Estimada (días)")]
    [Range(1, 365, ErrorMessage = "La duración estimada debe estar entre 1 y 365 días.")]
    public int EstimatedDurationDays { get; set; } = 1;

    public ICollection<OrderProcess> OrderProcesses { get; set; } = new List<OrderProcess>();
}
