using System.ComponentModel.DataAnnotations;

namespace DAW_Victor_Arévalo_Laborario_04.Models;

public class ProductionOrder
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El número de orden es obligatorio.")]
    [StringLength(50, ErrorMessage = "El número de orden no puede superar los 50 caracteres.")]
    [Display(Name = "Número de Orden")]
    public string OrderNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
    [StringLength(200, ErrorMessage = "El nombre del producto no puede superar los 200 caracteres.")]
    [Display(Name = "Nombre del Producto")]
    public string ProductName { get; set; } = string.Empty;

    [Required(ErrorMessage = "La cantidad a producir es obligatoria.")]
    [Range(1, int.MaxValue, ErrorMessage = "La cantidad a producir debe ser mayor que cero.")]
    [Display(Name = "Cantidad a Producir")]
    public int Quantity { get; set; }

    [Required(ErrorMessage = "La fecha de inicio es obligatoria.")]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha de Inicio")]
    public DateTime StartDate { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    [Display(Name = "Fecha de Finalización")]
    public DateTime? EndDate { get; set; }

    [Required(ErrorMessage = "El estado es obligatorio.")]
    [StringLength(50)]
    [Display(Name = "Estado")]
    public string Status { get; set; } = "Pendiente";

    [Display(Name = "Fecha de Creación")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<OrderProcess> OrderProcesses { get; set; } = new List<OrderProcess>();
}
