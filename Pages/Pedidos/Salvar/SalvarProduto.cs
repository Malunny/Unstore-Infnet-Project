using System.ComponentModel.DataAnnotations;
using UnstoreProjectADS.Core.Entidades;

namespace UnstoreProjectADS.Pages.Pedidos.Salvar;

public class SalvarProduto
{
    [Required] public Produto Produto { get; set; }
    [Required] public IFormFile Imagem { get; set; }
}