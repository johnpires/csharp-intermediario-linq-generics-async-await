namespace TaskManagerAsync.Services;

using TaskManagerAsync.Models;

/// <summary>
/// Serviço de relatórios que utiliza LINQ extensivamente.
/// Demonstra:
/// - GroupBy, OrderBy, Select, Where (LINQ)
/// - Agregações e projeções de dados
/// - Relatórios complexos com múltiplas camadas de dados
/// </summary>
public class RelatorioService
{
    private readonly TarefaService _tarefaService;

    public RelatorioService(TarefaService tarefaService)
    {
        _tarefaService = tarefaService;
    }

    /// <summary>
    /// Gera um relatório de tarefas agrupadas por status.
    /// </summary>
    public async Task<RelatorioStatus> RelatorioTarefasPorStatusAsync(CancellationToken cancellationToken = default)
    {
        var tarefas = await _tarefaService.ObterTodasAsTarefasAsync(cancellationToken);

        // Agrupar tarefas por status usando LINQ GroupBy
        var agrupadosPorStatus = tarefas
            .GroupBy(t => t.Status)
            .Select(g => new ItemStatusRelatorio
            {
                Status = g.Key,
                Quantidade = g.Count(),
                Tarefas = g.OrderByDescending(t => t.Prioridade).ToList()
            })
            .OrderBy(r => r.Status)
            .ToList();

        var total = tarefas.Count;
        var concluidas = agrupadosPorStatus
            .FirstOrDefault(r => r.Status == StatusTarefa.Concluida)?.Quantidade ?? 0;

        var percentualConclusao = total > 0 ? (concluidas * 100.0) / total : 0;

        return new RelatorioStatus
        {
            DataGeracao = DateTime.Now,
            TotalTarefas = total,
            TarefasConcluidas = concluidas,
            PercentualConclusao = percentualConclusao,
            Itens = agrupadosPorStatus
        };
    }

    /// <summary>
    /// Gera um relatório de tarefas agrupadas por prioridade.
    /// </summary>
    public async Task<RelatorioPrioridade> RelatorioTarefasPorPrioridadeAsync(CancellationToken cancellationToken = default)
    {
        var tarefas = await _tarefaService.ObterTodasAsTarefasAsync(cancellationToken);

        // Agrupar por prioridade
        var agrupadosPorPrioridade = tarefas
            .GroupBy(t => t.Prioridade)
            .Select(g => new ItemPrioridadeRelatorio
            {
                Prioridade = g.Key,
                Quantidade = g.Count(),
                Pendentes = g.Count(t => t.Status == StatusTarefa.Pendente),
                EmAndamento = g.Count(t => t.Status == StatusTarefa.EmAndamento),
                Concluidas = g.Count(t => t.Status == StatusTarefa.Concluida),
                Tarefas = g.OrderByDescending(t => t.DataLimite).ToList()
            })
            .OrderByDescending(r => r.Prioridade)
            .ToList();

        var tarefasUrgentes = agrupadosPorPrioridade
            .FirstOrDefault(r => r.Prioridade == Prioridade.Urgente)?.Quantidade ?? 0;

        return new RelatorioPrioridade
        {
            DataGeracao = DateTime.Now,
            TotalTarefas = tarefas.Count,
            TarefasUrgentes = tarefasUrgentes,
            Itens = agrupadosPorPrioridade
        };
    }

    /// <summary>
    /// Gera um relatório de tarefas agrupadas por tag.
    /// </summary>
    public async Task<RelatorioTag> RelatorioTarefasPorTagAsync(CancellationToken cancellationToken = default)
    {
        var tarefas = await _tarefaService.ObterTodasAsTarefasAsync(cancellationToken);

        // Expandir tarefas por tags e agrupar
        var agrupadosPorTag = tarefas
            .SelectMany(t => t.Tags.Select(tag => new { Tag = tag, Tarefa = t }))
            .GroupBy(x => x.Tag)
            .Select(g => new ItemTagRelatorio
            {
                Tag = g.Key,
                Quantidade = g.Count(),
                Tarefas = g.Select(x => x.Tarefa).Distinct().ToList(),
                TaxaConclusao = CalcularTaxaConclusao(g.Select(x => x.Tarefa).Distinct().ToList())
            })
            .OrderByDescending(r => r.Quantidade)
            .ToList();

        return new RelatorioTag
        {
            DataGeracao = DateTime.Now,
            TotalTags = agrupadosPorTag.Count,
            TotalTarefasComTags = tarefas.Count(t => t.Tags.Count > 0),
            Itens = agrupadosPorTag
        };
    }

    /// <summary>
    /// Gera um relatório com métricas gerais do sistema.
    /// </summary>
    public async Task<RelatorioMetricas> RelatorioMetricasAsync(CancellationToken cancellationToken = default)
    {
        var tarefas = await _tarefaService.ObterTodasAsTarefasAsync(cancellationToken);
        var atrasadas = await _tarefaService.ObterTarefasAtrasadasAsync(cancellationToken);

        var totalTarefas = tarefas.Count;
        var tarefasConcluidas = tarefas.Count(t => t.Status == StatusTarefa.Concluida);
        var tarefasPendentes = tarefas.Count(t => t.Status == StatusTarefa.Pendente);
        var tarefasEmAndamento = tarefas.Count(t => t.Status == StatusTarefa.EmAndamento);
        var tarefasCanceladas = tarefas.Count(t => t.Status == StatusTarefa.Cancelada);

        // Calcular tempo médio para conclusão
        var tarefasConcluidasComTempo = tarefas
            .Where(t => t.Status == StatusTarefa.Concluida && t.ConcluidoEm.HasValue)
            .Select(t => new
            {
                t.CriadoEm,
                ConcluidoEm = t.ConcluidoEm!.Value,
                TempoParaConcluir = t.ConcluidoEm!.Value - t.CriadoEm
            })
            .ToList();

        var tempoMedioConclusao = tarefasConcluidasComTempo.Count > 0
            ? TimeSpan.FromSeconds(tarefasConcluidasComTempo.Average(t => t.TempoParaConcluir.TotalSeconds))
            : TimeSpan.Zero;

        // Tarefas próximas ao vencimento
        var proximasVencer = tarefas
            .Where(t => t.DataLimite.HasValue &&
                       t.DataLimite > DateTime.Now &&
                       t.DataLimite <= DateTime.Now.AddDays(3) &&
                       t.Status != StatusTarefa.Concluida)
            .ToList();

        return new RelatorioMetricas
        {
            DataGeracao = DateTime.Now,
            TotalTarefas = totalTarefas,
            TarefasConcluidas = tarefasConcluidas,
            TarefasPendentes = tarefasPendentes,
            TarefasEmAndamento = tarefasEmAndamento,
            TarefasCanceladas = tarefasCanceladas,
            TarefasAtrasadas = atrasadas.Count,
            TarefasProximasAoVencimento = proximasVencer.Count,
            PercentualConclusao = totalTarefas > 0 ? (tarefasConcluidas * 100.0) / totalTarefas : 0,
            TempoMedioPAraConclusao = tempoMedioConclusao,
            TarefaComMaiorPrioridade = tarefas
                .Where(t => t.Status != StatusTarefa.Concluida && t.Status != StatusTarefa.Cancelada)
                .OrderByDescending(t => t.Prioridade)
                .FirstOrDefault()
        };
    }

    /// <summary>
    /// Gera um relatório de tarefas vencidas ou próximas a vencer.
    /// </summary>
    public async Task<RelatorioVencimento> RelatorioVencimentoAsync(CancellationToken cancellationToken = default)
    {
        var tarefas = await _tarefaService.ObterTodasAsTarefasAsync(cancellationToken);
        var agora = DateTime.Now;

        var vencidas = tarefas
            .Where(t => t.EstaAtrasada)
            .OrderBy(t => t.DataLimite)
            .ToList();

        var proximasAVencer = tarefas
            .Where(t => t.DataLimite.HasValue &&
                       t.DataLimite > agora &&
                       t.DataLimite <= agora.AddDays(3) &&
                       t.Status != StatusTarefa.Concluida)
            .OrderBy(t => t.DataLimite)
            .ToList();

        var semDataLimite = tarefas
            .Where(t => !t.DataLimite.HasValue && t.Status != StatusTarefa.Concluida)
            .ToList();

        return new RelatorioVencimento
        {
            DataGeracao = DateTime.Now,
            TarefasVencidas = vencidas,
            TarefasProximasAVencer = proximasAVencer,
            TarefasSemDataLimite = semDataLimite,
            TotalVencidas = vencidas.Count,
            TotalProximasAVencer = proximasAVencer.Count,
            TotalSemDataLimite = semDataLimite.Count
        };
    }

    /// <summary>
    /// Exporta dados de tarefas em formato CSV.
    /// </summary>
    public async Task<string> ExportarCSVAsync(CancellationToken cancellationToken = default)
    {
        var tarefas = await _tarefaService.ObterTodasAsTarefasAsync(cancellationToken);

        var linhas = new List<string>
        {
            "ID,Título,Descrição,Prioridade,Status,Data Criação,Data Conclusão,Data Limite,Tags,Atrasada"
        };

        linhas.AddRange(tarefas.Select(t => FormatarLinhaCSV(t)));

        return string.Join(Environment.NewLine, linhas);
    }

    /// <summary>
    /// Calcula a taxa de conclusão para um conjunto de tarefas.
    /// </summary>
    private static double CalcularTaxaConclusao(List<TarefaItem> tarefas)
    {
        if (tarefas.Count == 0)
            return 0;

        var concluidas = tarefas.Count(t => t.Status == StatusTarefa.Concluida);
        return (concluidas * 100.0) / tarefas.Count;
    }

    /// <summary>
    /// Formata uma tarefa como linha CSV.
    /// </summary>
    private static string FormatarLinhaCSV(TarefaItem tarefa)
    {
        var tags = string.Join(";", tarefa.Tags);
        return $"\"{tarefa.Id}\",\"{tarefa.Titulo}\",\"{tarefa.Descricao}\"," +
               $"\"{tarefa.Prioridade}\",\"{tarefa.Status}\"," +
               $"\"{tarefa.CriadoEm:yyyy-MM-dd HH:mm:ss}\"," +
               $"\"{(tarefa.ConcluidoEm?.ToString("yyyy-MM-dd HH:mm:ss") ?? "")}\"," +
               $"\"{(tarefa.DataLimite?.ToString("yyyy-MM-dd HH:mm:ss") ?? "")}\"," +
               $"\"{tags}\",\"{tarefa.EstaAtrasada}\"";
    }
}

// Modelos de Relatórios

/// <summary>
/// Relatório de tarefas agrupadas por status.
/// </summary>
public class RelatorioStatus
{
    public DateTime DataGeracao { get; set; }
    public int TotalTarefas { get; set; }
    public int TarefasConcluidas { get; set; }
    public double PercentualConclusao { get; set; }
    public List<ItemStatusRelatorio> Itens { get; set; } = [];
}

public class ItemStatusRelatorio
{
    public StatusTarefa Status { get; set; }
    public int Quantidade { get; set; }
    public List<TarefaItem> Tarefas { get; set; } = [];
}

/// <summary>
/// Relatório de tarefas agrupadas por prioridade.
/// </summary>
public class RelatorioPrioridade
{
    public DateTime DataGeracao { get; set; }
    public int TotalTarefas { get; set; }
    public int TarefasUrgentes { get; set; }
    public List<ItemPrioridadeRelatorio> Itens { get; set; } = [];
}

public class ItemPrioridadeRelatorio
{
    public Prioridade Prioridade { get; set; }
    public int Quantidade { get; set; }
    public int Pendentes { get; set; }
    public int EmAndamento { get; set; }
    public int Concluidas { get; set; }
    public List<TarefaItem> Tarefas { get; set; } = [];
}

/// <summary>
/// Relatório de tarefas agrupadas por tag.
/// </summary>
public class RelatorioTag
{
    public DateTime DataGeracao { get; set; }
    public int TotalTags { get; set; }
    public int TotalTarefasComTags { get; set; }
    public List<ItemTagRelatorio> Itens { get; set; } = [];
}

public class ItemTagRelatorio
{
    public string Tag { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public List<TarefaItem> Tarefas { get; set; } = [];
    public double TaxaConclusao { get; set; }
}

/// <summary>
/// Relatório de métricas gerais.
/// </summary>
public class RelatorioMetricas
{
    public DateTime DataGeracao { get; set; }
    public int TotalTarefas { get; set; }
    public int TarefasConcluidas { get; set; }
    public int TarefasPendentes { get; set; }
    public int TarefasEmAndamento { get; set; }
    public int TarefasCanceladas { get; set; }
    public int TarefasAtrasadas { get; set; }
    public int TarefasProximasAoVencimento { get; set; }
    public double PercentualConclusao { get; set; }
    public TimeSpan TempoMedioPAraConclusao { get; set; }
    public TarefaItem? TarefaComMaiorPrioridade { get; set; }
}

/// <summary>
/// Relatório de vencimento de tarefas.
/// </summary>
public class RelatorioVencimento
{
    public DateTime DataGeracao { get; set; }
    public List<TarefaItem> TarefasVencidas { get; set; } = [];
    public List<TarefaItem> TarefasProximasAVencer { get; set; } = [];
    public List<TarefaItem> TarefasSemDataLimite { get; set; } = [];
    public int TotalVencidas { get; set; }
    public int TotalProximasAVencer { get; set; }
    public int TotalSemDataLimite { get; set; }
}
