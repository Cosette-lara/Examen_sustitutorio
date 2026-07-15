using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExamenProductosAPI.Models;

[Table("Productos")]
public class Producto
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int IdProducto { get; set; }

    [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
    [StringLength(
        100,
        ErrorMessage = "El nombre del producto debe tener como máximo 100 caracteres."
    )]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(
        250,
        ErrorMessage = "La descripción debe tener como máximo 250 caracteres."
    )]
    public string? Descripcion { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    [Range(
        typeof(decimal),
        "0.01",
        "99999999.99",
        ErrorMessage = "El precio del producto debe ser mayor que cero."
    )]
    public decimal Precio { get; set; }

    [Range(
        0,
        int.MaxValue,
        ErrorMessage = "El stock del producto no puede ser negativo."
    )]
    public int Stock { get; set; }

    public DateTime FechaRegistro { get; set; }

    public bool Estado { get; set; }
}