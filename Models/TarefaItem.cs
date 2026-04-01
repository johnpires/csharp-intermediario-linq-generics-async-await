namespace TaskManagerAsync.Models;

/// <summary>
/// Record que representa um item de tarefa no sistema.
/// Utiliza record para demonstrar modelagem imutável em C#.
/// </summary>
public record TarefaItem(
    Guid Id,
    string Titulo,
    string Descricao,
    Prioridade Prioridade,
    StatusTarefa Status,
    DateTime CriadoEm,
    DateTime? ConcluidoEm,
    DateTime? DataLimite,
    List<string> Tags)
{
    /// <summary>
    /// Propriedade computada que indica se a tarefa está atrasada.
    /// Uma tarefa está atrasada quando não foi concluída e a data limite já passou.
    /// </summary>
    public bool EstaAtrasada =>
        Status != StatusTarefa.Concluida &&
        DataLimite.HasValue &&
        DataLimite < DateTime.Now;

    /// <summary>
    /// Cria uma nova instância de TarefaItem com o status atualizado.
    /// Demonstra pattern matching com records através do construtor.
    /// </summary>
    public TarefaItem ComNovoStatus(StatusTarefa novoStatus) =>
        this with { Status = novoStatus };

    /// <summary>
    /// Cria uma nova instância marcando a tarefa como concluída.
    /// </summary>
    public TarefaItem MarcarConcluida() =>
        this with
        {
            Status = StatusTarefa.Concluida,
            ConcluidoEm = DateTime.Now
        };

    /// <summary>
    /// Cria uma nova instância marcando a tarefa como cancelada.
    /// </summary>
    public TarefaItem MarcarCancelada() =>
        this with
        {
            Status = StatusTarefa.Cancelada,
            ConcluidoEm = DateTime.Now
        };

    /// <summary>
    /// Cria uma nova instância com tags adicionais.
    /// </summary>
    public TarefaItem ComTags(List<string> novasTags) =>
        this with { Tags = novasTags };

    /// <summary>
    /// Cria uma nova instância adicionando uma tag à tarefa.
    /// </summary>
    public TarefaItem AdicionarTag(string tag)
    {
        if (!Tags.Contains(tag))
        {
            var novasTags = new List<string>(Tags) { tag };
            return this with { Tags = novasTags };
        }
        return this;
    }
}
