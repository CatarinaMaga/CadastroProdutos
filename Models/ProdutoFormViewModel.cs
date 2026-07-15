using System.ComponentModel.DataAnnotations;

namespace CadastroProdutos.Models;

public class ProdutoFormViewModel
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Informe o nome."), StringLength(120)] public string Nome { get; set; } = string.Empty;
    [Required(ErrorMessage = "Informe o código."), StringLength(40)] public string Codigo { get; set; } = string.Empty;
    [Display(Name = "Preço base"), Range(0, 999999999)] public decimal PrecoBase { get; set; }
    public bool Ativo { get; set; } = true;
    [MinLength(1, ErrorMessage = "Adicione pelo menos uma embalagem.")]
    public List<EmbalagemInput> Embalagens { get; set; } = [new()];
}

public class EmbalagemInput
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Informe a descrição."), StringLength(80)] public string Descricao { get; set; } = string.Empty;
    [Required(ErrorMessage = "Informe a unidade."), StringLength(20)] public string Unidade { get; set; } = string.Empty;
    [Display(Name = "Fator de conversão"), Range(0.0001, 999999)] public decimal FatorConversao { get; set; } = 1;
    [Display(Name = "Código de barras"), StringLength(30)] public string? CodigoBarras { get; set; }
    [Display(Name = "Preço de venda"), Range(0, 999999999)] public decimal PrecoVenda { get; set; }
}
