namespace TaskManagerAsync.Events;

using TaskManagerAsync.Models;

/// <summary>
/// EventArgs customizado para eventos relacionados a tarefas.
/// Demonstra o padrão de eventos (delegates e EventArgs) em C#.
/// </summary>
public class TarefaEventArgs : EventArgs
{
    /// <summary>
    /// A tarefa envolvida no evento.
    /// </summary>
    public TarefaItem Tarefa { get; }

    /// <summary>
    /// Descrição da ação que desencadeou o evento.
    /// Exemplo: "Criada", "Concluída", "Cancelada"
    /// </summary>
    public string Acao { get; }

    /// <summary>
    /// Timestamp de quando o evento foi disparado.
    /// </summary>
    public DateTime Timestamp { get; }

    /// <summary>
    /// Inicializa uma nova instância de TarefaEventArgs.
    /// </summary>
    /// <param name="tarefa">A tarefa envolvida no evento</param>
    /// <param name="acao">A descrição da ação</param>
    public TarefaEventArgs(TarefaItem tarefa, string acao)
    {
        Tarefa = tarefa;
        Acao = acao;
        Timestamp = DateTime.Now;
    }

    /// <summary>
    /// Retorna uma representação em string do evento.
    /// </summary>
    public override string ToString() =>
        $"[{Timestamp:HH:mm:ss}] Tarefa '{Tarefa.Titulo}' - Ação: {Acao}";
}
