using CopaHAS.Data;
using CopaHAS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("[controller]")]
public class JogosSelecoesController : ControllerBase
{
    private readonly DataContext _context;
    public JogosSelecoesController(DataContext context)
    {
        _context = context;
    }

   
}