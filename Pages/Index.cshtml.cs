using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using UnstoreProjectADS.Core.Entidades;
using UnstoreProjectADS.Dados.Repositorios.Produtos;

namespace UnstoreProjectADS.Pages;

public class IndexModel(RepositorioProdutos repositorioProdutos) : PageModel
{
    public ICollection<Produto> ProdutosRecentes { get; private set; } = [];

    public async Task OnGetAsync()
    {
        ProdutosRecentes = await repositorioProdutos.ObterUltimosAsync();
    }
}
