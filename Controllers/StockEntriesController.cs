using Microsoft.AspNetCore.Mvc;
using StockManagAPI.Models;
using StockManagAPI.Data;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class StockEntriesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public StockEntriesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/stockentries
    [HttpGet]
    public async Task<ActionResult<IEnumerable<StockEntry>>> GetEntries()
    {
        return await _context.StockEntries.ToListAsync();
    }

    // POST: api/stockentries
    [HttpPost]
public async Task<ActionResult<StockEntry>> AddEntry([FromBody] StockEntry entry)
{
    var product = await _context.Products.FindAsync(entry.ProductId);
    if (product == null)
        return NotFound("Produit introuvable");

    //  Synchronisation du stock
    product.QuantityInStock += entry.QuantityAdded;

    // Enregistrement de l’entrée
    _context.StockEntries.Add(entry);

    // Mise à jour du produit
    _context.Products.Update(product);

    await _context.SaveChangesAsync();

    return CreatedAtAction(nameof(GetEntries), new { id = entry.Id }, entry);
}

    [ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ProductsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/products
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
    {
        return await _context.Products.ToListAsync();
    }
}

}
