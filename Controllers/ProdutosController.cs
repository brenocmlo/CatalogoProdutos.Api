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

    // 🔹 GET com filtros + paginação + ordenação
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Produto>>> GetProdutos(
        [FromQuery] string? nome,
        [FromQuery] string? categoria,
        [FromQuery] decimal? precoMin,
        [FromQuery] decimal? precoMax,
        [FromQuery] bool? ativo,

        // Paginação
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,

        // Ordenação
        [FromQuery] string? orderBy = "nome",
        [FromQuery] string? direction = "asc"
    )
    {
        IQueryable<Produto> query = _context.Produtos;

        // 🔹 Filtros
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

        // 🔹 Ordenação (segura contra null)
        var order = orderBy?.ToLower() ?? "nome";
        var dir = direction?.ToLower() ?? "asc";

        query = (order, dir) switch
        {
            ("preco", "desc") => query.OrderByDescending(p => p.Preco),
            ("preco", _)      => query.OrderBy(p => p.Preco),

            ("data", "desc")  => query.OrderByDescending(p => p.DataCadastro),
            ("data", _)       => query.OrderBy(p => p.DataCadastro),

            (_, "desc")       => query.OrderByDescending(p => p.Nome),
            _                 => query.OrderBy(p => p.Nome)
        };

        // 🔹 Paginação
        var totalItems = await query.CountAsync();

        var produtos = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        // 🔹 Retorno com metadados
        return Ok(new
        {
            totalItems,
            page,
            pageSize,
            totalPages = (int)Math.Ceiling(totalItems / (double)pageSize),
            data = produtos
        });
    }
}
