using Microsoft.AspNetCore.Mvc;
using StockManagAPI.Models;
using StockManagAPI.Data;
using Microsoft.EntityFrameworkCore;

[ApiController]


[Route("api/[controller]")]
public class StockExitsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public StockExitsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/stockexits
    [HttpGet]
    public async Task<ActionResult<IEnumerable<StockExit>>> GetExits()
    {
        return await _context.StockExit.ToListAsync(); // ← corrigé ici
    }

    // POST: api/stockexits
    [HttpPost]
    public async Task<ActionResult<StockExit>> AddExit([FromBody] StockExit exit)
    {
        var product = await _context.Products.FindAsync(exit.ProductId);
        if (product == null)
            return NotFound("Produit introuvable");

        if (product.QuantityInStock < exit.QuantityRemoved)
            return BadRequest("Stock insuffisant");

        product.QuantityInStock -= exit.QuantityRemoved;

        _context.StockExit.Add(exit);
        _context.Products.Update(product);

        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetExits), new { id = exit.Id }, exit);
    }
}
