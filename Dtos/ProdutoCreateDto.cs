using System.ComponentModel.DataAnnotations;

namespace CatalogoProdutos.Api.Dtos;

public class ProdutoCreateDto
{
    [Required]
    [MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Descricao { get; set; }

    [Required]
    public decimal Preco { get; set; }

    [Required]
    public int Estoque { get; set; }

    [Required]
    public string Categoria { get; set; } = string.Empty;

    public string? ImagemUrl { get; set; }
}
