using CadastroProdutos.Models;

namespace CadastroProdutos.Facades;

public interface IProdutoFacade
{
    Task<IReadOnlyList<Produto>> ListarAsync();
    Task<Produto?> ObterAsync(int id);
    Task CriarAsync(ProdutoFormViewModel model);
    Task AtualizarAsync(ProdutoFormViewModel model);
    Task ExcluirAsync(int id);
}
