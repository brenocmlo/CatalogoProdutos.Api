using System.ComponentModel.DataAnnotations;
namespace CatalogoProdutos.Api.Models;


public class Produto
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Nome { get; set; }

    [MaxLength(500)]
    public string? Descricao { get; set; }

    [Required]
    public decimal Preco { get; set; }

    [Required]
    public int Estoque { get; set; }

    [Required]
    public string Categoria { get; set; }

    public string? ImagemUrl { get; set; }

    public bool Ativo { get; set; } = true;

    public DateTime DataCadastro { get; set; } = DateTime.Now;
}
