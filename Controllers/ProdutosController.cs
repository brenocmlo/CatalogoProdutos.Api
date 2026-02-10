using CatalogoProdutos.Api.Data;
using CatalogoProdutos.Api.Models;
using CatalogoProdutos.Api.Dtos;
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

    // 🔹 POST - Criar produto
    [HttpPost]
    public async Task<ActionResult<ProdutoReadDto>> CreateProduto(ProdutoCreateDto dto)
    {
        var produto = new Produto
        {
            Nome = dto.Nome,
            Descricao = dto.Descricao,
            Preco = dto.Preco,
            Estoque = dto.Estoque,
            Categoria = dto.Categoria,
            ImagemUrl = dto.ImagemUrl,
            Ativo = true
        };

        _context.Produtos.Add(produto);
        await _context.SaveChangesAsync();

        var readDto = MapToReadDto(produto);

        // retorna 201 corretamente
        return CreatedAtAction(nameof(GetProdutos), null, readDto);
    }

    // 🔹 GET - Filtros + Paginação + Ordenação
    [HttpGet]
    public async Task<ActionResult> GetProdutos(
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

        // 🔹 Ordenação (null-safe)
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

        var data = produtos.Select(MapToReadDto);

        return Ok(new
        {
            totalItems,
            page,
            pageSize,
            totalPages = (int)Math.Ceiling(totalItems / (double)pageSize),
            data
        });
    }

    // 🔹 Mapper simples (boa prática)
    private static ProdutoReadDto MapToReadDto(Produto p)
    {
        return new ProdutoReadDto
        {
            Id = p.Id,
            Nome = p.Nome,
            Descricao = p.Descricao,
            Preco = p.Preco,
            Estoque = p.Estoque,
            Categoria = p.Categoria,
            Ativo = p.Ativo,
            DataCadastro = p.DataCadastro
        };
    }
}
