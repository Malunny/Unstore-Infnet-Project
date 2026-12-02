using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using UnstoreProjectADS.Core.Entidades;
using UnstoreProjectADS.Core.Servicos.Conta;
using UnstoreProjectADS.Dados;

namespace UnstoreProjectADS.Pages;

[Authorize(Roles = "Cliente")]
public class PaginaClienteCarrinho(ServicoDadosDaConta servicoDadosDaConta) : PageModel
{
    public Cliente? Cliente { get; set; }
    public Carrinho? Carrinho { get; set; }
    public async Task OnGetAsync([FromServices] ContextoDados contextoDados)
    {
        var cliente = await servicoDadosDaConta.ColetarDadosDeCliente(User);

        if (!cliente.Ok)
            return;
        
        Cliente = cliente.Dados;
        Carrinho = cliente.Dados!.Carrinho;
    }
}