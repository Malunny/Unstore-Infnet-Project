using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using UnstoreProjectADS.Core.Entidades;
using UnstoreProjectADS.Core.Servicos.Compartilhado.Respostas;
using UnstoreProjectADS.Dados;
using UnstoreProjectADS.Dados.Repositorios.Usuarios.Clientes;

namespace UnstoreProjectADS.Core.Servicos.Conta;

public class ServicoDadosDaConta(ContextoDados contextoDados, RepositorioCliente repositorioCliente)
{
    public async Task<RespostaServicoComDados<Cliente>> ColetarDadosDeCliente(ClaimsPrincipal usuario)
    {
        var resposta = new RespostaServicoComDados<Cliente>();
        
        var emailDoCliente = usuario.ColetarEmail();

        if (emailDoCliente == null)
        {
            resposta.AdicionarErro("Email do cliente não está registrado em suas claims.");
            return resposta;
        }

        var cliente = await repositorioCliente
            .ObterClienteComTodasEntidadesPorEmailAsync(emailDoCliente);
        
        if (cliente == null)
        {
            resposta.AdicionarErro("Não existe cliente com esse email");
            return resposta;
        }

        resposta.Dados = cliente;

        return resposta;
    }
}