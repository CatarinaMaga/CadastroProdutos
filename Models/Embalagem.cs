using System.ComponentModel.DataAnnotations;

namespace CadastroProdutos.Models;

public class Embalagem
{
    public int Id { get; set; }
    public int ProdutoId { get; set; }
    [Required, StringLength(80)] public string Descricao { get; set; } = string.Empty;
    [Required, StringLength(20)] public string Unidade { get; set; } = string.Empty;
    [Range(0.0001, 999999)] public decimal FatorConversao { get; set; } = 1;
    [StringLength(30)] public string? CodigoBarras { get; set; }
    [Range(0, 999999999)] public decimal PrecoVenda { get; set; }
    public Produto Produto { get; set; } = null!;
}
