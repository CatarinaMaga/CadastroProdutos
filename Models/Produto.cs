using System.ComponentModel.DataAnnotations;

namespace CadastroProdutos.Models;

public class Produto
{
    public int Id { get; set; }
    [Required, StringLength(120)] public string Nome { get; set; } = string.Empty;
    [Required, StringLength(40)] public string Codigo { get; set; } = string.Empty;
    [Range(0, 999999999)] public decimal PrecoBase { get; set; }
    public bool Ativo { get; set; } = true;
    public List<Embalagem> Embalagens { get; set; } = [];
}
