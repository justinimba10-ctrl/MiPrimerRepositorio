using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AppUtn.Entidades;

[Route("api/[controller]")]
[ApiController]
public class FacturaDetallesController : ControllerBase
{
    private readonly AppUtnApiContext _context;
    public FacturaDetallesController(AppUtnApiContext context)
    {
        _context = context;
    }

    // GET: api/FacturaDetalle
    [HttpGet]
    public async Task<ActionResult<IEnumerable<FacturaDetalle>>> GetFacturaDetalle()
    {
        return await _context.FacturaDetalles.ToListAsync();
    }

    // GET: api/FacturaDetalle/5
    [HttpGet("{id}")]
    public async Task<ActionResult<FacturaDetalle>> GetDetalleFactura(int id)
    {
        var detallefactura = await _context.FacturaDetalles
            .Where(d => d.Id == id)
            .Include(d => d.Factura)
            .Include(d => d.Producto)
            .Include(d => d.Factura.Cliente)
            .Include(d => d.Factura.Proveedor)
            .ToListAsync();

        if (detallefactura == null || detallefactura.Count == 0)
        {
            return NotFound();
        }

        return detallefactura[0];
    }

    // PUT: api/FacturaDetalle/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutFacturaDetalle(int? id, FacturaDetalle facturadetalle)
    {
        if (id != facturadetalle.Id)
        {
            return BadRequest();
        }

        _context.Entry(facturadetalle).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!FacturaDetalleExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/FacturaDetalle
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<FacturaDetalle>> PostFacturaDetalle(FacturaDetalle facturadetalle)
    {
        _context.FacturaDetalles.Add(facturadetalle);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetFacturaDetalle", new { id = facturadetalle.Id }, facturadetalle);
    }

    // DELETE: api/FacturaDetalle/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteFacturaDetalle(int? id)
    {
        var facturadetalle = await _context.FacturaDetalles.FindAsync(id);
        if (facturadetalle == null)
        {
            return NotFound();
        }

        _context.FacturaDetalles.Remove(facturadetalle);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool FacturaDetalleExists(int? id)
    {
        return _context.FacturaDetalles.Any(e => e.Id == id);
    }
}
