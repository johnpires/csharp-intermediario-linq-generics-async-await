namespace TaskManagerAsync.Models;

/// <summary>
/// Enum que representa os níveis de prioridade de uma tarefa
/// </summary>
public enum Prioridade
{
    /// <summary>
    /// Prioridade baixa - tarefas que podem ser feitas quando houver tempo
    /// </summary>
    Baixa = 0,

    /// <summary>
    /// Prioridade média - tarefas normais que devem ser concluídas em tempo hábil
    /// </summary>
    Media = 1,

    /// <summary>
    /// Prioridade alta - tarefas importantes que devem ser priorizadas
    /// </summary>
    Alta = 2,

    /// <summary>
    /// Prioridade urgente - tarefas críticas que devem ser feitas imediatamente
    /// </summary>
    Urgente = 3
}
