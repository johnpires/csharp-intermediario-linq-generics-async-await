namespace TaskManagerAsync.Models;

/// <summary>
/// Enum que representa os possíveis status de uma tarefa
/// </summary>
public enum StatusTarefa
{
    /// <summary>
    /// A tarefa ainda não foi iniciada
    /// </summary>
    Pendente = 0,

    /// <summary>
    /// A tarefa está sendo executada
    /// </summary>
    EmAndamento = 1,

    /// <summary>
    /// A tarefa foi concluída com sucesso
    /// </summary>
    Concluida = 2,

    /// <summary>
    /// A tarefa foi cancelada e não será concluída
    /// </summary>
    Cancelada = 3
}
