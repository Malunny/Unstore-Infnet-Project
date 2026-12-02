using Microsoft.EntityFrameworkCore;
using UnstoreProjectADS.Core.Entidades;
using UnstoreProjectADS.Core.Enums;
using UnstoreProjectADS.Core.Extensoes;
using UnstoreProjectADS.Core.Servicos;
using UnstoreProjectADS.Core.Servicos.Compra;
using UnstoreProjectADS.Core.Servicos.Conta;
using UnstoreProjectADS.Core.Servicos.Imagem;
using UnstoreProjectADS.Dados;
using UnstoreProjectADS.Dados.Repositorios.Compras;
using UnstoreProjectADS.Dados.Repositorios.Produtos;
using UnstoreProjectADS.Dados.Repositorios.Usuarios;
using UnstoreProjectADS.Dados.Repositorios.Usuarios.Clientes;
using UnstoreProjectADS.Dados.Repositorios.Usuarios.Funcionarios.Cargos;

namespace UnstoreProjectADS;

public static class Configuracao
{
    public static void AdicionarServicos(this WebApplicationBuilder construtor)
    {
        construtor.Services.AddTransient<ServicoConta>();
        construtor.Services.AddTransient<ServicoProduto>();
        construtor.Services.AddTransient<RepositorioUsuario>();
        construtor.Services.AddTransient<RepositorioCargos>();
        construtor.Services.AddTransient<ServicoCompra>();
        construtor.Services.AddTransient<ServicoImagem>();
        construtor.Services.AddTransient<RepositorioCompra>();
        construtor.Services.AddTransient<RepositorioProdutos>();
        construtor.Services.AddTransient<ServicoDadosDaConta>();
        construtor.Services.AddTransient<RepositorioCliente>();
    }

    public static void AlimentarVariaveisDeAmbiente(this WebApplicationBuilder construtor)
    {
        VariaveisAmbiente.Administrador.Senha = construtor.Configuration["Admin:Password"] ?? throw new ArgumentNullException("Admin:Passord");
        VariaveisAmbiente.Administrador.Nome = construtor.Configuration["Admin:Name"] ?? throw new ArgumentNullException("Admin:Name");
        VariaveisAmbiente.Administrador.Email = construtor.Configuration["Admin:Email"] ??  throw new ArgumentNullException("Admin:Email");
    }

    public static void AdicionarPoliticasAutorizacao(this WebApplicationBuilder construtor)
    {
        construtor.Services.AddAuthorization(opcoes =>
        {
            opcoes.AddPolicy("Cliente", politica => politica
                .RequireRole(Cargos.AdministradorSistema.PegarNome(),
                    Cargos.Cliente.PegarNome()));
            
            opcoes.AddPolicy("AdministradoresProduto", politica => politica.
                RequireRole(Cargos.AdministradorSistema.PegarNome(),
                    Cargos.Financeiro.PegarNome(),
                    Cargos.Vendas.PegarNome(),
                    Cargos.AdministradorEstoque.PegarNome()));

            opcoes.AddPolicy("AdministradorTotal", politica => politica.
                RequireRole(Cargos.AdministradorSistema.PegarNome()));
        });
    }

    public static void AdicionarBancoDeDados(this WebApplicationBuilder builder)
    {
        builder.Services.AddDbContext<ContextoDados>(opcoes =>
        {
            opcoes.UseSqlite("Data Source=app.db"); 
            AlimentarBancoDeDados(opcoes);
        });
    }

    private static void AlimentarBancoDeDados(DbContextOptionsBuilder opcoes)
    {
        opcoes.UseSeeding((db, _) =>
            {
                if (!db.Set<Cargo>().Any())
                {
                    var cargos = new List<Cargo>
                    {
                        new Cargo { Nome = Cargos.AdministradorEstoque.PegarNome() },
                        new Cargo { Nome = Cargos.Repositor.PegarNome() },
                        new Cargo { Nome = Cargos.Financeiro.PegarNome() },
                        new Cargo { Nome = Cargos.Logistica.PegarNome() },
                        new Cargo { Nome = Cargos.Vendas.PegarNome() },
                        new Cargo { Nome = Cargos.SAC.PegarNome() },
                        new Cargo { Nome = Cargos.AdministradorSistema.PegarNome() }
                    };
                    db.Set<Cargo>().AddRange(cargos);
                    db.SaveChanges();

                    var administradorSistema = new Funcionario();

                    administradorSistema.Nome = VariaveisAmbiente.Administrador.Nome;
                    administradorSistema.Email = VariaveisAmbiente.Administrador.Email;
                    administradorSistema.Senha = VariaveisAmbiente.Administrador.Senha;

                    administradorSistema.Cargo =
                        cargos.First(cargo => cargo.Nome == Cargos.AdministradorSistema.PegarNome());

                    db.Set<Funcionario>().Add(administradorSistema);
                    db.SaveChanges();
                }

                if (db.Set<Produto>().ToList().Count < 15)
                {
                    db.Set<Produto>().AddRange(
                        new Produto[]
                        {
                            new Produto
                            {
                                Nome = "Persiana Caixa Box",
                                Descricao = "Persiana Caixa Box",
                                Valor = 200,
                                QuantidadeEstoque = 10,
                                Imagem = new Imagem
                                {
                                    Url = "imagens/produtos/PersianaCaixaBox.jpeg"
                                }
                            },
                            new Produto
                            {
                                Nome = "Persiana de Bambu",
                                Descricao = "Persiana de Bambu",
                                Valor = 120,
                                QuantidadeEstoque = 10,
                                Imagem = new Imagem
                                {
                                    Url = "imagens/produtos/PersianaDeBambu.jpeg"
                                }
                            },
                            new Produto
                            {
                                Nome = "Persiana Moderna de Luanda",
                                Descricao = "Persiana Moderna de Luanda",
                                Valor = 100,
                                QuantidadeEstoque = 10,
                                Imagem = new Imagem
                                {
                                    Url = "imagens/produtos/PersianaModernaDeLuanda.jpeg"
                                }
                            }
                        });
                    db.SaveChanges();
                }
            });
    }
}