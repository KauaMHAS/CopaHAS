using System.Security.Cryptography.Pkcs;
using CopaHAS.Data;
using CopaHAS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("[controller]")]
public class JogosController : ControllerBase
{
    private readonly DataContext _context;
    public JogosController(DataContext context)
    {
        _context = context;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetSingle(int id)
    {
        try
        {
            Jogo jogos = await _context.TB_JOGOS
                .FirstOrDefaultAsync(eBusca => eBusca.Id == id);

            return Ok(jogos);
        }
        catch (System.Exception ex)
        {
            return BadRequest(ex.Message + "-" + ex.InnerException);
        }
    } 

    [HttpPost]
    public async Task<IActionResult> Add (Jogo jogo)
    {
        try
        {
            await _context.TB_JOGOS.AddAsync(jogo);
            await _context.SaveChangesAsync();
            return Ok(jogo);
        }
        catch (System.Exception ex)
        {
            return BadRequest(ex.Message + "-" + ex.InnerException);
        }
    }
}