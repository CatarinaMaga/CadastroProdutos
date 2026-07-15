using CadastroProdutos.Facades;
using CadastroProdutos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CadastroProdutos.Controllers;

public class ProdutosController(IProdutoFacade facade) : Controller
{
    public async Task<IActionResult> Index() => View(await facade.ListarAsync());

    public async Task<IActionResult> Details(int id) =>
        await facade.ObterAsync(id) is { } produto ? View(produto) : NotFound();

    public IActionResult Create() => View("Form", new ProdutoFormViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProdutoFormViewModel model)
    {
        if (!ModelState.IsValid) return View("Form", model);
        try { await facade.CriarAsync(model); }
        catch (DbUpdateException) { ModelState.AddModelError("Codigo", "Já existe um produto com este código."); return View("Form", model); }
        TempData["Sucesso"] = "Produto cadastrado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var p = await facade.ObterAsync(id);
        if (p is null) return NotFound();
        return View("Form", new ProdutoFormViewModel { Id = p.Id, Nome = p.Nome, Codigo = p.Codigo, PrecoBase = p.PrecoBase, Ativo = p.Ativo,
            Embalagens = p.Embalagens.Select(e => new EmbalagemInput { Id = e.Id, Descricao = e.Descricao, Unidade = e.Unidade, FatorConversao = e.FatorConversao, CodigoBarras = e.CodigoBarras, PrecoVenda = e.PrecoVenda }).ToList() });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProdutoFormViewModel model)
    {
        if (!ModelState.IsValid) return View("Form", model);
        try { await facade.AtualizarAsync(model); }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (DbUpdateException) { ModelState.AddModelError("Codigo", "Já existe um produto com este código."); return View("Form", model); }
        TempData["Sucesso"] = "Produto atualizado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try { await facade.ExcluirAsync(id); } catch (KeyNotFoundException) { return NotFound(); }
        TempData["Sucesso"] = "Produto excluído com sucesso.";
        return RedirectToAction(nameof(Index));
    }
}
