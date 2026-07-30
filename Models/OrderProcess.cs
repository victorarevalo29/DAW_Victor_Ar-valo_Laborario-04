using System.ComponentModel.DataAnnotations;

namespace DAW_Victor_Arévalo_Laborario_04.Models;

public class OrderProcess
{
    public int Id { get; set; }

    [Required]
    public int ProductionOrderId { get; set; }

    [Required]
    public int ManufacturingProcessId { get; set; }

    [Display(Name = "Completado")]
    public bool IsCompleted { get; set; } = false;

    [DataType(DataType.Date)]
    [Display(Name = "Fecha de Completado")]
    public DateTime? CompletedDate { get; set; }

    [StringLength(500)]
    [Display(Name = "Notas")]
    public string? Notes { get; set; }

    public ProductionOrder ProductionOrder { get; set; } = null!;
    public ManufacturingProcess ManufacturingProcess { get; set; } = null!;
}
