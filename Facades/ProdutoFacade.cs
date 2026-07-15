using CadastroProdutos.Data;
using CadastroProdutos.Models;
using Microsoft.EntityFrameworkCore;

namespace CadastroProdutos.Facades;

public class ProdutoFacade(AppDbContext db) : IProdutoFacade
{
    public async Task<IReadOnlyList<Produto>> ListarAsync() =>
        await db.Produtos.AsNoTracking().Include(p => p.Embalagens).OrderBy(p => p.Nome).ToListAsync();

    public Task<Produto?> ObterAsync(int id) =>
        db.Produtos.AsNoTracking().Include(p => p.Embalagens).FirstOrDefaultAsync(p => p.Id == id);

    public async Task CriarAsync(ProdutoFormViewModel model)
    {
        var produto = Mapear(model);
        db.Produtos.Add(produto);
        await db.SaveChangesAsync();
    }

    public async Task AtualizarAsync(ProdutoFormViewModel model)
    {
        var produto = await db.Produtos.Include(p => p.Embalagens).FirstOrDefaultAsync(p => p.Id == model.Id)
            ?? throw new KeyNotFoundException("Produto não encontrado.");
        produto.Nome = model.Nome.Trim();
        produto.Codigo = model.Codigo.Trim();
        produto.PrecoBase = model.PrecoBase;
        produto.Ativo = model.Ativo;
        db.Embalagens.RemoveRange(produto.Embalagens);
        produto.Embalagens = model.Embalagens.Select(Mapear).ToList();
        await db.SaveChangesAsync();
    }

    public async Task ExcluirAsync(int id)
    {
        var produto = await db.Produtos.FindAsync(id) ?? throw new KeyNotFoundException("Produto não encontrado.");
        db.Produtos.Remove(produto);
        await db.SaveChangesAsync();
    }

    private static Produto Mapear(ProdutoFormViewModel model) => new()
    {
        Nome = model.Nome.Trim(), Codigo = model.Codigo.Trim(), PrecoBase = model.PrecoBase,
        Ativo = model.Ativo, Embalagens = model.Embalagens.Select(Mapear).ToList()
    };

    private static Embalagem Mapear(EmbalagemInput e) => new()
    {
        Descricao = e.Descricao.Trim(), Unidade = e.Unidade.Trim(), FatorConversao = e.FatorConversao,
        CodigoBarras = string.IsNullOrWhiteSpace(e.CodigoBarras) ? null : e.CodigoBarras.Trim(), PrecoVenda = e.PrecoVenda
    };
}
