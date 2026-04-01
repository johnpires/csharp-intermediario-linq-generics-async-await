namespace TaskManagerAsync.Services;

using TaskManagerAsync.Events;
using TaskManagerAsync.Models;

/// <summary>
/// Serviço de negócio para gerenciamento de tarefas.
/// Demonstra:
/// - Delegates e Events para notificações
/// - Padrão de serviço com injeção de dependência
/// - Operações assíncronas com async/await
/// - CancellationToken para operações canceláveis
/// </summary>
public class TarefaService
{
    private readonly IRepositorio<TarefaItem> _repositorio;

    /// <summary>
    /// Evento disparado quando uma tarefa é criada.
    /// </summary>
    public event EventHandler<TarefaEventArgs>? TarefaCriada;

    /// <summary>
    /// Evento disparado quando uma tarefa é concluída.
    /// </summary>
    public event EventHandler<TarefaEventArgs>? TarefaConcluida;

    /// <summary>
    /// Evento disparado quando uma tarefa é cancelada.
    /// </summary>
    public event EventHandler<TarefaEventArgs>? TarefaCancelada;

    /// <summary>
    /// Evento disparado quando uma tarefa está atrasada.
    /// </summary>
    public event EventHandler<TarefaEventArgs>? TarefaAtrasada;

    public TarefaService(IRepositorio<TarefaItem> repositorio)
    {
        _repositorio = repositorio;
    }

    /// <summary>
    /// Cria uma nova tarefa e dispara o evento TarefaCriada.
    /// </summary>
    public async Task<TarefaItem> CriarTarefaAsync(
        string titulo,
        string descricao,
        Prioridade prioridade = Prioridade.Media,
        DateTime? dataLimite = null,
        List<string>? tags = null,
        CancellationToken cancellationToken = default)
    {
        var tarefa = new TarefaItem(
            id: Guid.NewGuid(),
            titulo: titulo,
            descricao: descricao,
            prioridade: prioridade,
            status: StatusTarefa.Pendente,
            criadoEm: DateTime.Now,
            concluidoEm: null,
            dataLimite: dataLimite,
            tags: tags ?? []);

        var tarefaCriada = await _repositorio.AdicionarAsync(tarefa, cancellationToken);

        // Disparar evento TarefaCriada
        TarefaCriada?.Invoke(this, new TarefaEventArgs(tarefaCriada, "Criada"));

        return tarefaCriada;
    }

    /// <summary>
    /// Marca uma tarefa como concluída e dispara o evento TarefaConcluida.
    /// </summary>
    public async Task<TarefaItem> ConcluirTarefaAsync(Guid idTarefa, CancellationToken cancellationToken = default)
    {
        var tarefa = await _repositorio.ObterPorIdAsync(idTarefa, cancellationToken)
            ?? throw new InvalidOperationException($"Tarefa com Id {idTarefa} não encontrada");

        var tarefaConcluida = tarefa.MarcarConcluida();
        var resultado = await _repositorio.AtualizarAsync(tarefaConcluida, cancellationToken);

        // Disparar evento TarefaConcluida
        TarefaConcluida?.Invoke(this, new TarefaEventArgs(resultado, "Concluída"));

        return resultado;
    }

    /// <summary>
    /// Marca uma tarefa como cancelada e dispara o evento TarefaCancelada.
    /// </summary>
    public async Task<TarefaItem> CancelarTarefaAsync(Guid idTarefa, CancellationToken cancellationToken = default)
    {
        var tarefa = await _repositorio.ObterPorIdAsync(idTarefa, cancellationToken)
            ?? throw new InvalidOperationException($"Tarefa com Id {idTarefa} não encontrada");

        var tarefaCancelada = tarefa.MarcarCancelada();
        var resultado = await _repositorio.AtualizarAsync(tarefaCancelada, cancellationToken);

        // Disparar evento TarefaCancelada
        TarefaCancelada?.Invoke(this, new TarefaEventArgs(resultado, "Cancelada"));

        return resultado;
    }

    /// <summary>
    /// Inicializa uma tarefa (muda status para EmAndamento).
    /// </summary>
    public async Task<TarefaItem> IniciarTarefaAsync(Guid idTarefa, CancellationToken cancellationToken = default)
    {
        var tarefa = await _repositorio.ObterPorIdAsync(idTarefa, cancellationToken)
            ?? throw new InvalidOperationException($"Tarefa com Id {idTarefa} não encontrada");

        var tarefaIniciada = tarefa.ComNovoStatus(StatusTarefa.EmAndamento);
        return await _repositorio.AtualizarAsync(tarefaIniciada, cancellationToken);
    }

    /// <summary>
    /// Obtém todas as tarefas de forma assíncrona.
    /// </summary>
    public async Task<List<TarefaItem>> ObterTodasAsTarefasAsync(CancellationToken cancellationToken = default)
    {
        return await _repositorio.ObterTodosAsync(cancellationToken);
    }

    /// <summary>
    /// Obtém uma tarefa pelo Id de forma assíncrona.
    /// </summary>
    public async Task<TarefaItem?> ObterTarefaPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _repositorio.ObterPorIdAsync(id, cancellationToken);
    }

    /// <summary>
    /// Filtra tarefas por status usando LINQ.
    /// </summary>
    public async Task<List<TarefaItem>> ObterTarefasPorStatusAsync(
        StatusTarefa status,
        CancellationToken cancellationToken = default)
    {
        return await _repositorio.BuscarAsync(t => t.Status == status, cancellationToken);
    }

    /// <summary>
    /// Filtra tarefas por prioridade usando LINQ.
    /// </summary>
    public async Task<List<TarefaItem>> ObterTarefasPorPrioridadeAsync(
        Prioridade prioridade,
        CancellationToken cancellationToken = default)
    {
        return await _repositorio.BuscarAsync(t => t.Prioridade == prioridade, cancellationToken);
    }

    /// <summary>
    /// Obtém tarefas que contêm uma tag específica.
    /// Demonstra busca com predicado complexo usando LINQ.
    /// </summary>
    public async Task<List<TarefaItem>> ObterTarefasPorTagAsync(
        string tag,
        CancellationToken cancellationToken = default)
    {
        return await _repositorio.BuscarAsync(
            t => t.Tags.Contains(tag, StringComparer.OrdinalIgnoreCase),
            cancellationToken);
    }

    /// <summary>
    /// Obtém tarefas atrasadas (data limite passou e não foram concluídas).
    /// </summary>
    public async Task<List<TarefaItem>> ObterTarefasAtrasadasAsync(CancellationToken cancellationToken = default)
    {
        return await _repositorio.BuscarAsync(t => t.EstaAtrasada, cancellationToken);
    }

    /// <summary>
    /// Obtém tarefas próximas ao vencimento (próximos 3 dias).
    /// </summary>
    public async Task<List<TarefaItem>> ObterTarefasProximasAoVencimentoAsync(
        CancellationToken cancellationToken = default)
    {
        var agora = DateTime.Now;
        var tresdiasafrente = agora.AddDays(3);

        return await _repositorio.BuscarAsync(
            t => t.DataLimite.HasValue &&
                 t.DataLimite >= agora &&
                 t.DataLimite <= tresdiasafrente &&
                 t.Status != StatusTarefa.Concluida,
            cancellationToken);
    }

    /// <summary>
    /// Busca tarefas pelo título (case-insensitive).
    /// </summary>
    public async Task<List<TarefaItem>> BuscarTarefasPorTituloAsync(
        string titulo,
        CancellationToken cancellationToken = default)
    {
        return await _repositorio.BuscarAsync(
            t => t.Titulo.Contains(titulo, StringComparison.OrdinalIgnoreCase),
            cancellationToken);
    }

    /// <summary>
    /// Busca tarefas pela descrição (case-insensitive).
    /// </summary>
    public async Task<List<TarefaItem>> BuscarTarefasPorDescricaoAsync(
        string descricao,
        CancellationToken cancellationToken = default)
    {
        return await _repositorio.BuscarAsync(
            t => t.Descricao.Contains(descricao, StringComparison.OrdinalIgnoreCase),
            cancellationToken);
    }

    /// <summary>
    /// Adiciona uma tag a uma tarefa existente.
    /// </summary>
    public async Task<TarefaItem> AdicionarTagAsync(
        Guid idTarefa,
        string tag,
        CancellationToken cancellationToken = default)
    {
        var tarefa = await _repositorio.ObterPorIdAsync(idTarefa, cancellationToken)
            ?? throw new InvalidOperationException($"Tarefa com Id {idTarefa} não encontrada");

        var tarefaComTag = tarefa.AdicionarTag(tag);
        return await _repositorio.AtualizarAsync(tarefaComTag, cancellationToken);
    }

    /// <summary>
    /// Obtém tarefas que correspondem a um predicado customizado.
    /// </summary>
    public async Task<List<TarefaItem>> BuscarComPredicadoAsync(
        Func<TarefaItem, bool> predicado,
        CancellationToken cancellationToken = default)
    {
        return await _repositorio.BuscarAsync(predicado, cancellationToken);
    }

    /// <summary>
    /// Verifica e notifica tarefas atrasadas.
    /// </summary>
    public async Task VerificarTarefasAtrasadasAsync(CancellationToken cancellationToken = default)
    {
        var atrasadas = await ObterTarefasAtrasadasAsync(cancellationToken);

        foreach (var tarefa in atrasadas)
        {
            TarefaAtrasada?.Invoke(this, new TarefaEventArgs(tarefa, "Atrasada"));
        }
    }

    /// <summary>
    /// Conta o número total de tarefas.
    /// </summary>
    public async Task<int> ContarTarefasAsync(CancellationToken cancellationToken = default)
    {
        return await _repositorio.ContarAsync(cancellationToken);
    }

    /// <summary>
    /// Conta tarefas por status usando LINQ.
    /// </summary>
    public async Task<Dictionary<StatusTarefa, int>> ContarTarefasPorStatusAsync(CancellationToken cancellationToken = default)
    {
        var tarefas = await ObterTodasAsTarefasAsync(cancellationToken);

        // Demonstrar GroupBy do LINQ
        return tarefas
            .GroupBy(t => t.Status)
            .ToDictionary(g => g.Key, g => g.Count());
    }

    /// <summary>
    /// Conta tarefas por prioridade usando LINQ.
    /// </summary>
    public async Task<Dictionary<Prioridade, int>> ContarTarefasPorPrioridadeAsync(CancellationToken cancellationToken = default)
    {
        var tarefas = await ObterTodasAsTarefasAsync(cancellationToken);

        return tarefas
            .GroupBy(t => t.Prioridade)
            .ToDictionary(g => g.Key, g => g.Count());
    }

    /// <summary>
    /// Obtém todas as tags únicas usando LINQ.
    /// </summary>
    public async Task<List<string>> ObterTagsUnicasAsync(CancellationToken cancellationToken = default)
    {
        var tarefas = await ObterTodasAsTarefasAsync(cancellationToken);

        return tarefas
            .SelectMany(t => t.Tags)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(t => t)
            .ToList();
    }

    /// <summary>
    /// Atualiza a prioridade de uma tarefa.
    /// </summary>
    public async Task<TarefaItem> AtualizarPrioridadeAsync(
        Guid idTarefa,
        Prioridade novaPrioridade,
        CancellationToken cancellationToken = default)
    {
        var tarefa = await _repositorio.ObterPorIdAsync(idTarefa, cancellationToken)
            ?? throw new InvalidOperationException($"Tarefa com Id {idTarefa} não encontrada");

        var tarefaAtualizada = tarefa with { Prioridade = novaPrioridade };
        return await _repositorio.AtualizarAsync(tarefaAtualizada, cancellationToken);
    }

    /// <summary>
    /// Remove uma tarefa do repositório.
    /// </summary>
    public async Task<bool> RemoverTarefaAsync(Guid idTarefa, CancellationToken cancellationToken = default)
    {
        return await _repositorio.RemoverAsync(idTarefa, cancellationToken);
    }
}
