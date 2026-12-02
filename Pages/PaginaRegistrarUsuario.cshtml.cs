using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using UnstoreProjectADS.Core.Servicos.Compartilhado.Respostas;
using UnstoreProjectADS.Core.Servicos.Conta;
using UnstoreProjectADS.Pages.Pedidos;
using UnstoreProjectADS.Pages.Pedidos.Registrar;

namespace UnstoreProjectADS.Pages;

public class PaginaRegistrarUsuario(ServicoConta servicoConta) : PageModel
{
    [BindProperty] public bool IsInvalid { get; set; } = false;
    [BindProperty] public PedidoDeRegistroCliente Form { get; set; } = new();
    [BindProperty] public RespostaServico RespostaValidacao { get; set; } = new();
    public void OnGet()
    {
        
    }

    public async Task<IActionResult> OnPostAsync(PedidoDeRegistroCliente form)
    {
        if (!ModelState.IsValid)
            return Page();
        
        RespostaValidacao = await servicoConta.RegistrarClienteAsync(form);

        if (!RespostaValidacao.Ok)
            return Page();

        var identidadeUsuario = await servicoConta.IniciarSessao(form.Email, form.Senha);

        if (!identidadeUsuario.Ok)
        {
            RespostaValidacao.AdicionarErro("Alguma problema ocorreu ao entrar na conta, tente iniciar sessão com email e senha.");
            return Page();
        }

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, identidadeUsuario.Dados!);
        
        return Redirect("/Index");
    }
}