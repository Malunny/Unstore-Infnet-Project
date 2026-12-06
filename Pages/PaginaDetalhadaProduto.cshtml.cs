using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using UnstoreProjectADS.Core.Entidades;
using UnstoreProjectADS.Core.Servicos;
using UnstoreProjectADS.Dados;
using UnstoreProjectADS.Pages.Pedidos.Salvar;

namespace UnstoreProjectADS.Pages;

public class PaginaDetalhadaProduto : PageModel
{
    public Produto? Produto { get; set; }
    [BindProperty] public int QuantidadeSelecionada { get; set; } = 1;
    public async Task OnGetAsync([FromRoute] int produtoId,
        [FromServices] ServicoProduto servicoProduto)
    {
        var produto = await servicoProduto.ObterPorId(produtoId);
        
        if (produto == null)
            return;
        
        Produto = produto;
    }

    public IActionResult OnPostRetornar()
    {
        return RedirectToPage("/PaginaListagemProdutos");
    }
    
    public async Task<IActionResult> OnPostAdicionarCarrinhoAsync([FromRoute] int produtoId,
        [FromServices] ContextoDados contextoDados,
        [FromServices] ServicoProduto servicoProduto)
    {
        var usuarioEmail = User.FindFirstValue(ClaimTypes.Email);
        if (usuarioEmail == null)
            return Redirect("/iniciarSessao");
        
        var cliente = await contextoDados.Clientes
            .Include(u => u.Carrinho)
            .ThenInclude(c => c.ProdutosCarrinho)
            .FirstOrDefaultAsync(u => u.Email == usuarioEmail);

        if (cliente == null)
        {
            TempData["ProblemaAdicionarCarrinho"] = "Você não é um cliente para adicionar ao carrinho.";
            return Page();
        }
        
        Produto = await servicoProduto.ObterPorId(produtoId);

        if (Produto == null)
            return Page();

        var produto = cliente.Carrinho.ProdutosCarrinho.FirstOrDefault(pc => pc.ProdutoId == Produto.Id);

        if (produto != null)
            return Page();

        cliente.Carrinho.ProdutosCarrinho.Add(new ProdutoCarrinho { ProdutoId = Produto.Id, CarrinhoId = cliente.Carrinho.Id, Quantidade = QuantidadeSelecionada });
        
        await contextoDados.SaveChangesAsync();

        TempData["StatusCarrinho"] = "Adicionado ao carrinho!";
        
        return RedirectToPage(nameof(PaginaDetalhadaProduto));
    }

    public async Task<IActionResult> OnPostAdicionarEComprarAsync([FromRoute] int produtoId,
        [FromServices] ContextoDados contextoDados,
        [FromServices] ServicoProduto servicoProduto)
    {
        var usuarioEmail = User.FindFirstValue(ClaimTypes.Email);
        if (usuarioEmail == null)
            return Redirect("/iniciarSessao");
        
        var cliente = await contextoDados.Clientes
            .Include(u => u.Carrinho)
            .ThenInclude(c => c.ProdutosCarrinho)
            .FirstOrDefaultAsync(u => u.Email == usuarioEmail);

        if (cliente == null)
        {
            TempData["ProblemaAdicionarCarrinho"] = "Você não é um cliente para adicionar ao carrinho.";
            return Page();
        }
        
        Produto = await servicoProduto.ObterPorId(produtoId);

        if (Produto == null)
            return Page();
        
        var produto = cliente.Carrinho.ProdutosCarrinho.FirstOrDefault(pc => pc.ProdutoId == Produto.Id);

        if (produto != null)
            produto.Quantidade += QuantidadeSelecionada;
        else
            cliente.Carrinho.ProdutosCarrinho.Add(new ProdutoCarrinho { ProdutoId = produtoId, Quantidade = QuantidadeSelecionada });
                
        await contextoDados.SaveChangesAsync();

        TempData["StatusCarrinho"] = "Adicionado ao carrinho!";
        
        return RedirectToPage("/PaginaClienteComprar");
    }
}