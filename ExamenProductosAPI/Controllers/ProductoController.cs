
using ExamenProductosAPI.Data;
using ExamenProductosAPI.DTOs;
using ExamenProductosAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExamenProductosAPI.Controllers;

[ApiController]
[Route("api/productos")]
[Produces("application/json")]
public class ProductosController : ControllerBase
{
    private readonly ProductosDbContext _context;

    public ProductosController(ProductosDbContext context)
    {
        _context = context;
    }

    // GET: /api/productos
    [HttpGet]
    [ProducesResponseType(
        typeof(IEnumerable<Producto>),
        StatusCodes.Status200OK
    )]
    public async Task<ActionResult<IEnumerable<Producto>>> ListarProductos()
    {
        var productos = await _context.Productos
            .AsNoTracking()
            .OrderBy(p => p.IdProducto)
            .ToListAsync();

        return Ok(productos);
    }

    // GET: /api/productos/1
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Producto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Producto>> BuscarProductoPorId(int id)
    {
        var producto = await _context.Productos
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.IdProducto == id);

        if (producto is null)
        {
            return NotFound(new
            {
                mensaje = $"No se encontró el producto con ID {id}."
            });
        }

        return Ok(producto);
    }

    // POST: /api/productos
    [HttpPost]
    [ProducesResponseType(typeof(Producto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Producto>> RegistrarProducto(
        [FromBody] ProductoCrearDto productoDto
    )
    {
        var producto = new Producto
        {
            Nombre = productoDto.Nombre.Trim(),
            Descripcion = string.IsNullOrWhiteSpace(productoDto.Descripcion)
                ? null
                : productoDto.Descripcion.Trim(),
            Precio = productoDto.Precio,
            Stock = productoDto.Stock,
            FechaRegistro = DateTime.Now,
            Estado = productoDto.Estado
        };

        _context.Productos.Add(producto);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(BuscarProductoPorId),
            new { id = producto.IdProducto },
            producto
        );
    }

    // PUT: /api/productos/1
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ModificarProducto(
        int id,
        [FromBody] ProductoActualizarDto productoDto
    )
    {
        var producto = await _context.Productos
            .FirstOrDefaultAsync(p => p.IdProducto == id);

        if (producto is null)
        {
            return NotFound(new
            {
                mensaje = $"No se encontró el producto con ID {id}."
            });
        }

        producto.Nombre = productoDto.Nombre.Trim();

        producto.Descripcion =
            string.IsNullOrWhiteSpace(productoDto.Descripcion)
                ? null
                : productoDto.Descripcion.Trim();

        producto.Precio = productoDto.Precio;
        producto.Stock = productoDto.Stock;
        producto.Estado = productoDto.Estado;

        // No se modifica FechaRegistro porque debe conservarse.
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: /api/productos/1
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> EliminarProducto(int id)
    {
        var producto = await _context.Productos
            .FirstOrDefaultAsync(p => p.IdProducto == id);

        if (producto is null)
        {
            return NotFound(new
            {
                mensaje = $"No se encontró el producto con ID {id}."
            });
        }

        _context.Productos.Remove(producto);

        await _context.SaveChangesAsync();

        return NoContent();
    }
}