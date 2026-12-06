using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using UnstoreProjectADS.Core.Entidades;
using UnstoreProjectADS.Core.Servicos;
using UnstoreProjectADS.Pages.Pedidos.Salvar;

namespace UnstoreProjectADS.Pages;

[Authorize(Policy = "AdministradoresProduto")]
public class PaginaAdministracaoProdutos : PageModel
{
    [BindProperty(SupportsGet = true)] public bool Creating { get; set; } = false;

    [BindProperty(SupportsGet = true, Name = "produtoId")] public int ProdutoId { get; set; } = 0;
    [BindProperty] public SalvarProduto FormularioProduto { get; set; } = new();
    public async Task OnGetAsync([FromServices] ServicoProduto servicoProduto)
    {
        if (ProdutoId == 0) 
        {
            Creating = true;
            FormularioProduto.Produto = new Produto();
            return;
        }

        var produto = await servicoProduto.ObterPorId(ProdutoId);

        if (produto == null)
        {
            Creating = true;
            FormularioProduto.Produto = new Produto();
            return;
        }
        
        FormularioProduto.Produto = produto;
    }

    public async Task<IActionResult> OnPostAsync([FromServices] ServicoProduto servicoProduto)
    {
        if (FormularioProduto.Produto.Id == 0)
            FormularioProduto.Produto.Id = ProdutoId;

        Creating = FormularioProduto.Produto.Id == 0;
        
        var produtoFoiSalvo = await servicoProduto.SalvarProdutoComImagem(FormularioProduto.Produto, FormularioProduto.Imagem);

        if (!produtoFoiSalvo)
            TempData["ProdutoNaoSalvo"] = Creating
                ? "Selecione uma imagem para cadastrar o produto."
                : "O produto não conseguiu ser salvo.";
        
        if (produtoFoiSalvo)
            TempData["ProdutoSalvo"] = "O produto foi salvo com sucesso.";
        
        return Page();
    }
}