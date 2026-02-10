using CatalogoProdutos.Api.Data;
using CatalogoProdutos.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CatalogoProdutos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutosController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProdutosController(AppDbContext context)
    {
        _context = context;
    }

    // 🔹 GET com filtros
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Produto>>> GetProdutos(
        [FromQuery] string? nome,
        [FromQuery] string? categoria,
        [FromQuery] decimal? precoMin,
        [FromQuery] decimal? precoMax,
        [FromQuery] bool? ativo
    )
    {
        IQueryable<Produto> query = _context.Produtos;

        if (!string.IsNullOrEmpty(nome))
            query = query.Where(p => p.Nome.Contains(nome));

        if (!string.IsNullOrEmpty(categoria))
            query = query.Where(p => p.Categoria == categoria);

        if (precoMin.HasValue)
            query = query.Where(p => p.Preco >= precoMin);

        if (precoMax.HasValue)
            query = query.Where(p => p.Preco <= precoMax);

        if (ativo.HasValue)
            query = query.Where(p => p.Ativo == ativo);

        return Ok(await query.ToListAsync());
    }
}
