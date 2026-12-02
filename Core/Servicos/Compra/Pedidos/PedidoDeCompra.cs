using UnstoreProjectADS.Core.Entidades;

namespace UnstoreProjectADS.Core.Servicos.Compra.Pedidos;

public class PedidoDeCompra
{
    public Cliente Cliente { get; set; }
    public Endereco? EnderecoParaEntrega { get;set; }
    public string FormaPagamento { get; set; }
    
    private PedidoDeCompra() { }
    
    public static PedidoDeCompra CriarPedidoDeCompraPeloCliente(Cliente cliente, Endereco enderecoDeEntrega)
    {
        return new PedidoDeCompra
        {
            Cliente = cliente,
            EnderecoParaEntrega = enderecoDeEntrega,
        };
    }
}