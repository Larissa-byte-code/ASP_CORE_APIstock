using Microsoft.AspNetCore.Mvc;
using StockManagAPI.Models;
using StockManagAPI.Data;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public CategoriesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/categories
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Category>>> GetCategories()
    {
        return await _context.Categories.ToListAsync();
    }

    // GET: api/categories/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Category>> GetCategory(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null)
            return NotFound();

        return category;
    }

    // POST: api/categories
    [HttpPost]
public async Task<ActionResult<Category>> AddCategory([FromBody] Category category)
{
    try
    {
        if (string.IsNullOrWhiteSpace(category.Name))
            return BadRequest("Le nom de la catégorie est requis.");

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetCategory), new { id = category.Id }, category);
    }
    catch (Exception ex)
    {
        Console.WriteLine("Erreur lors de l'ajout de la catégorie : " + ex.Message);
        return StatusCode(500, "Erreur interne du serveur.");
    }
}


    // PUT: api/categories/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCategory(int id, [FromBody] Category updatedCategory)
    {
        if (id != updatedCategory.Id)
            return BadRequest("ID mismatch");

        var existingCategory = await _context.Categories.FindAsync(id);
        if (existingCategory == null)
            return NotFound();

        existingCategory.Name = updatedCategory.Name;
        await _context.SaveChangesAsync();

        return Ok(existingCategory);
    }

    // DELETE: api/categories/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null)
            return NotFound();

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
