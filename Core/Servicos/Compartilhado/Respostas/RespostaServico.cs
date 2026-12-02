namespace UnstoreProjectADS.Core.Servicos.Compartilhado.Respostas;

public class RespostaServico
{
    public List<string> MensagensErro { get; set; } = new();
    public List<string> Mensagens { get; set; } = new();
    public bool Ok { get; set; } = true;

    public string PegarErrosListados()
    {
        return string.Join(", ", MensagensErro);
    }

    public void AdicionarErro(string mensagem)
    {
        MensagensErro.Add(mensagem);
        Ok = false;
    }

    public void AdicionarVariosErros(IEnumerable<string> mensagens)
    {
        foreach (var mensagem in mensagens)
        {
            AdicionarErro(mensagem);
        }
    }

    public void AdicionarMensagem(string mensagem)
    {
        Mensagens.Add(mensagem);
    }
}