using CopaHAS.Data;
using CopaHAS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("[controller]")]
public class TecnicosController : ControllerBase
{
    private readonly DataContext _context;
    public TecnicosController(DataContext context)
    {
        _context = context;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetSingle(int id)
    {
        try
        {
            Tecnico tecnicos = await _context.TB_TECNICOS
                .FirstOrDefaultAsync(eBusca => eBusca.Id == id);

            return Ok(tecnicos);
        }
        catch (System.Exception ex)
        {
            return BadRequest(ex.Message + "-" + ex.InnerException);
        }
    } 

    [HttpGet("Getall")]
    public async Task<IActionResult> Get()
    {
        try
        {
            List<Tecnico> lista = await _context.TB_TECNICOS
                .Include(s => s.SelecaoIdNavegacao).ToListAsync();
            return Ok(lista);
        }
        catch (System.Exception ex)
        {
            return BadRequest(ex.Message + "-" + ex.InnerException);
        }
    } 
}