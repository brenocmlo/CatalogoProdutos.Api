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

    // ===============================
    // 1️⃣ GET /api/produtos (lista + filtros)
    // ===============================
    [HttpGet]
    public async Task<ActionResult> GetProdutos(
        [FromQuery] string? nome,
        [FromQuery] string? categoria,
        [FromQuery] decimal? precoMin,
        [FromQuery] decimal? precoMax,
        [FromQuery] bool? ativo,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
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
            query = query.Where(p => p.Preco >= precoMin.Value);

        if (precoMax.HasValue)
            query = query.Where(p => p.Preco <= precoMax.Value);

        if (ativo.HasValue)
            query = query.Where(p => p.Ativo == ativo.Value);

        // 🔹 Ordenação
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

        var totalItems = await query.CountAsync();

        var produtos = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ProdutoReadDto
            {
                Id = p.Id,
                Nome = p.Nome,
                Descricao = p.Descricao,
                Preco = p.Preco,
                Estoque = p.Estoque,
                Categoria = p.Categoria,
                Ativo = p.Ativo,
                DataCadastro = p.DataCadastro
            })
            .ToListAsync();

        return Ok(new
        {
            totalItems,
            page,
            pageSize,
            totalPages = (int)Math.Ceiling(totalItems / (double)pageSize),
            data = produtos
        });
    }

    // ===============================
    // 2️⃣ GET /api/produtos/{id}
    // ===============================
    [HttpGet("{id}")]
    public async Task<ActionResult<ProdutoReadDto>> GetProdutoById(int id)
    {
        var produto = await _context.Produtos.FindAsync(id);

        if (produto == null)
            return NotFound();

        var dto = new ProdutoReadDto
        {
            Id = produto.Id,
            Nome = produto.Nome,
            Descricao = produto.Descricao,
            Preco = produto.Preco,
            Estoque = produto.Estoque,
            Categoria = produto.Categoria,
            Ativo = produto.Ativo,
            DataCadastro = produto.DataCadastro
        };

        return Ok(dto);
    }

    // ===============================
    // 3️⃣ POST /api/produtos
    // ===============================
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

        var readDto = new ProdutoReadDto
        {
            Id = produto.Id,
            Nome = produto.Nome,
            Descricao = produto.Descricao,
            Preco = produto.Preco,
            Estoque = produto.Estoque,
            Categoria = produto.Categoria,
            Ativo = produto.Ativo,
            DataCadastro = produto.DataCadastro
        };

        return CreatedAtAction(nameof(GetProdutoById), new { id = produto.Id }, readDto);
    }

    // ===============================
    // 4️⃣ PUT /api/produtos/{id}
    // ===============================
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduto(int id, ProdutoCreateDto dto)
    {
        var produto = await _context.Produtos.FindAsync(id);

        if (produto == null)
            return NotFound();

        produto.Nome = dto.Nome;
        produto.Descricao = dto.Descricao;
        produto.Preco = dto.Preco;
        produto.Estoque = dto.Estoque;
        produto.Categoria = dto.Categoria;
        produto.ImagemUrl = dto.ImagemUrl;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // ===============================
    // 5️⃣ DELETE /api/produtos/{id}
    // ===============================
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduto(int id)
    {
        var produto = await _context.Produtos.FindAsync(id);

        if (produto == null)
            return NotFound();

        _context.Produtos.Remove(produto);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
