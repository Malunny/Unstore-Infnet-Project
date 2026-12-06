using Microsoft.EntityFrameworkCore;
using UnstoreProjectADS.Core.Entidades;
using UnstoreProjectADS.Core.Servicos.Compartilhado.Respostas;
using UnstoreProjectADS.Core.Servicos.Compra.Pedidos;
using UnstoreProjectADS.Core.Servicos.Compra.Respostas;
using UnstoreProjectADS.Dados;

namespace UnstoreProjectADS.Core.Servicos.Compra;

public class ServicoCompra(ContextoDados contexto)
{
    public readonly string[] FormasDePagamentoValidas = {"Pix", "Cartão de crédito", "Boleto"};
    public async Task<RespostaServicoComDados<RespostaCompraDetalhada>> PegarDadosDetalhadosCompra(int compraId)
    {
        var resposta = new RespostaServicoComDados<RespostaCompraDetalhada>();

        var compra = await contexto.Compras
            .AsNoTracking()
            .Include(compra => compra.Encomenda)
            .Include(compra => compra.ProdutosCompra)
                .ThenInclude(produtoCOmpra => produtoCOmpra.Produto)
            .FirstOrDefaultAsync(compra => compra.Id == compraId);

        if (compra == null)
        {
            resposta.AdicionarErro($"Compra de id {compraId} não foi encontrada.");
            return resposta;
        }

        resposta.Dados = new RespostaCompraDetalhada(compra);
        
        return resposta;
    }

    public async Task<ICollection<RespostaCompraDetalhada>> PegarVariosDadosDetalhadasCompra(IEnumerable<int> compraIds)
    {
        var respostas = new List<RespostaCompraDetalhada>();
        foreach (var compraId in compraIds)
        {
            var dados = await PegarDadosDetalhadosCompra(compraId);
            if (!dados.Ok || dados.Dados == null)
                continue;
            respostas.Add(dados.Dados);
        }
        return respostas;
    }

    public async Task<RespostaServico> RealizarCompra(PedidoDeCompra pedidoDeCompra)
    {
        var resposta = new RespostaServico();

        var produtosPodemSerComprados = VerificarProdutosPodemSerComprados(pedidoDeCompra);

        if (!produtosPodemSerComprados)
        {
            resposta.AdicionarErro("Um produto foi adicionado com mais quantidade do que o estoque possui.");
            return resposta;
        }
        
        var produtos = pedidoDeCompra.Cliente.Carrinho.PegarProdutos();
        
        if (!produtos.Any())
        {
            resposta.AdicionarErro("Carrinho do usuário está vazio");
            return resposta;
        }

        if (pedidoDeCompra.EnderecoParaEntrega == null)
        {
            resposta.AdicionarErro("Endereço de entrega inválido.");
            return resposta;
        }

        if (!FormasDePagamentoValidas.Contains(pedidoDeCompra.FormaPagamento))
        {
            resposta.AdicionarErro("Forma de pagamento inválida.");
            return resposta;
        }

        if (produtos.Any(produto => produto.QuantidadeEstoque < 1))
        {
            resposta.AdicionarErro("Há produtos do carrinho sem estoque.");
            return resposta;
        }

        var compra = new Entidades.Compra
        {
            ClienteId = pedidoDeCompra.Cliente.Id,
            RealizadaEm = DateTime.Now,
            FormaDePagamento = pedidoDeCompra.FormaPagamento
        };

        foreach (var produtoCarrinho in pedidoDeCompra.Cliente.Carrinho.ProdutosCarrinho)
        {
            var produtoCompra = new ProdutoCompra
            {
                CompraId = compra.Id,
                ProdutoId = produtoCarrinho.Produto.Id,
                ValorNoMomento = produtoCarrinho.Produto.Valor,
                QuantidadeCompra = produtoCarrinho.Quantidade
            };
            
            compra.ProdutosCompra.Add(produtoCompra);
            
            produtoCarrinho.Produto.QuantidadeEstoque -= produtoCarrinho.Quantidade;
        }

        var encomenda = new Encomenda
        {
            CompraId = compra.Id,
            EnderecoId = pedidoDeCompra.EnderecoParaEntrega.Id,
            EstadoEntrega = "Aguardando envio",
            PrevisaoEntrega = DateTime.Now.AddDays(7)
        };
        
        compra.Encomenda = encomenda;

        pedidoDeCompra.Cliente.Carrinho.ProdutosCarrinho.Clear();
        
        await contexto.AddAsync(compra);
        await contexto.SaveChangesAsync();

        return resposta;
    }

    private bool VerificarProdutosPodemSerComprados(PedidoDeCompra pedidoDeCompra)
    {
        var carrinho = pedidoDeCompra.Cliente.Carrinho;

        foreach (var produtoCarrinho in carrinho.ProdutosCarrinho)
        {
            if (produtoCarrinho.Quantidade > produtoCarrinho.Produto.QuantidadeEstoque)
            {
                return false;
            }
        }

        return true;
    }
}