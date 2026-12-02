using Microsoft.EntityFrameworkCore;
using UnstoreProjectADS.Core.Entidades;
using UnstoreProjectADS.Dados.Contratos.Repositorios;

namespace UnstoreProjectADS.Dados.Repositorios.Usuarios.Clientes;

public class RepositorioCliente : IRepositorio<Cliente>
{
    private readonly ContextoDados _contextoBancoDados;
    public RepositorioCliente(ContextoDados contextoBancoDados)
    {
        _contextoBancoDados = contextoBancoDados;
    }
    
    public async Task<ICollection<Cliente>> ObterTodosAsync()
    {
        return await _contextoBancoDados.Clientes.ToListAsync();
    }

    public async Task<Cliente?> ObterPorIdAsync(int id)
    {
        return await _contextoBancoDados.Clientes.FirstOrDefaultAsync(cliente => cliente.Id == id);
    }

    public async Task<Cliente?> ObterClienteComTodasEntidadesPorIdAsync(int id)
    {
        var cliente = await _contextoBancoDados.Clientes
            .Include(cliente => cliente.Carrinho)
                .ThenInclude(carrinho => carrinho.ProdutosCarrinho)
                .ThenInclude(pc => pc.Produto)
            .Include(cliente => cliente.Enderecos)
            .FirstOrDefaultAsync(cliente => cliente.Id == cliente.CarrinhoId);

        return cliente;
    }
    
    public async Task<Cliente?> ObterClienteComTodasEntidadesPorEmailAsync(string email)
    {
        var cliente = await _contextoBancoDados.Clientes
            .Include(cliente => cliente.Carrinho)
            .ThenInclude(carrinho => carrinho.ProdutosCarrinho)
            .ThenInclude(pc => pc.Produto)
            .Include(cliente => cliente.Enderecos)
            .FirstOrDefaultAsync(cliente => cliente.Email == email);

        return cliente;
    }

    public async Task<bool> SalvarAsync(Cliente entidade)
    {
        if (entidade.Id == 0)
        {
            await _contextoBancoDados.Clientes.AddAsync(entidade);
            await _contextoBancoDados.SaveChangesAsync();
            return true;
        }
        
        var cliente = await _contextoBancoDados.Clientes.FirstOrDefaultAsync(c => c.Id == entidade.Id);

        if (cliente == null)
        {
            throw new KeyNotFoundException($"Cliente de Id {entidade.Id} não foi enccontrado.");
        }
        
        _contextoBancoDados.Entry(cliente).CurrentValues.SetValues(entidade);
        await _contextoBancoDados.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeletarPorIdAsync(int id)
    {
        var cliente = await _contextoBancoDados.Clientes.FirstOrDefaultAsync(cliente => cliente.Id == id);

        if (cliente == null)
            return false;
        
        _contextoBancoDados.Clientes.Remove(cliente);
        await _contextoBancoDados.SaveChangesAsync();

        return true;
    }
}