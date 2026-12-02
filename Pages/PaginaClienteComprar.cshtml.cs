using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using UnstoreProjectADS.Core.Entidades;
using UnstoreProjectADS.Core.Servicos.Compra;
using UnstoreProjectADS.Core.Servicos.Compra.Pedidos;
using UnstoreProjectADS.Core.Servicos.Conta;
using UnstoreProjectADS.Dados;

namespace UnstoreProjectADS.Pages;

[Authorize(Roles = "Cliente")]
public class PaginaClienteComprar : PageModel
{
    public Cliente? Cliente { get; set; }
    public decimal Frete { get; } = 20m;
    public decimal TotalProdutos => Cliente?.Carrinho.PegarProdutos()
        .Sum(produto => produto.Valor) ?? 0;
    public string[] FormasPagamento { get; set; }

    [BindProperty] public int EnderecoId { get; set; }
    [BindProperty] public string FormaPagamento { get; set; } = string.Empty;

    private readonly ServicoCompra _servicoCompra;
    private readonly ServicoDadosDaConta _servicoDadosDaConta;

    public PaginaClienteComprar(ServicoCompra servicoCompra, ServicoDadosDaConta servicoDadosDaConta)
    {
        _servicoCompra = servicoCompra;
        _servicoDadosDaConta = servicoDadosDaConta;
        
        FormasPagamento = servicoCompra.FormasDePagamentoValidas;
    }

    public async Task OnGetAsync([FromServices] ContextoDados contextoDados)
    {
        Cliente = await ObterCliente(contextoDados);
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var resultadoServicoCliente = await _servicoDadosDaConta.ColetarDadosDeCliente(User);

        if (!resultadoServicoCliente.Ok)
        {
            ViewData["Erros"] = resultadoServicoCliente.PegarErrosListados();
            return Page();
        }

        var cliente = resultadoServicoCliente.Dados;
        var enderecoSelecionado = cliente?.Enderecos.FirstOrDefault(end => end.Id == EnderecoId);

        if (enderecoSelecionado == null)
        {
            ViewData["Erros"] = "Endereço não encontrado!";
            return Page();
        }
        
        var pedidoDeCompra = PedidoDeCompra.CriarPedidoDeCompraPeloCliente(cliente, enderecoSelecionado);

        pedidoDeCompra.FormaPagamento = FormaPagamento;
        
        var realizacaoCompra = await _servicoCompra.RealizarCompra(pedidoDeCompra);
        
        if (!realizacaoCompra.Ok)
        {
            ViewData["Erros"] = resultadoServicoCliente.PegarErrosListados();
            return Page();
        }
        
        return RedirectToPage("./PaginaCompraRealizada");
    }

    private async Task<Cliente?> ObterCliente(ContextoDados contextoDados)
    {
        var clienteEmail = User.FindFirstValue(ClaimTypes.Email);

        if (clienteEmail == null)
            return null;

        var cliente = await contextoDados.Clientes
            .Include(cliente => cliente.Carrinho)
            .ThenInclude(carrinho => carrinho.ProdutosCarrinho)
            .ThenInclude(pc => pc.Produto)
            .Include(cliente => cliente.Enderecos)
            .FirstOrDefaultAsync(cliente => cliente.Email == clienteEmail);

        return cliente;
    }
}