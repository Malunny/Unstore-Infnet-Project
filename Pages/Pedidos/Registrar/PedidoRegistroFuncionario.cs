using System.ComponentModel.DataAnnotations;
using UnstoreProjectADS.Core.Entidades;

namespace UnstoreProjectADS.Pages.Pedidos.Registrar;

public class PedidoRegistroFuncionario : PedidoRegistro
{
    [Required(ErrorMessage = "O funcionário precisa ter um cargo.")]
    public int CargoId { get; set; }
    
    public Funcionario ConverterParaFuncionario()
    {
        return new Funcionario
        {
            Nome = Nome ?? string.Empty,
            Email = Email ?? string.Empty,
            Senha = Senha ?? string.Empty,
            CargoId = CargoId
        };
    }
}