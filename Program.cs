using TaskManagerAsync.Services;
using TaskManagerAsync.Models;
using TaskManagerAsync.Extensions;

// Criar repositório genérico para persistência
var repositorio = new JsonRepositorio<TarefaItem>("tarefas.json");

// Criar serviços
var tarefaService = new TarefaService(repositorio);
var relatorioService = new RelatorioService(tarefaService);

// Inscrever-se em eventos (demonstra delegates e events)
tarefaService.TarefaCriada += MostrarNotificacaoTarefaCriada;
tarefaService.TarefaConcluida += MostrarNotificacaoTarefaConcluida;
tarefaService.TarefaCancelada += MostrarNotificacaoTarefaCancelada;
tarefaService.TarefaAtrasada += MostrarNotificacaoTarefaAtrasada;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// Menu interativo com suporte a CancellationToken
var executando = true;
while (executando)
{
    using var cts = new CancellationTokenSource();
    var ct = cts.Token;

    try
    {
        MostrarMenu();
        Console.Write("Escolha uma opção: ");
        var opcao = Console.ReadLine()?.ToUpper() ?? "";

        Console.WriteLine();

        switch (opcao)
        {
            case "1":
                await ListarTarefas(ct);
                break;
            case "2":
                await CriarTarefa(ct);
                break;
            case "3":
                await BuscarTarefas(ct);
                break;
            case "4":
                await ConcluirTarefa(ct);
                break;
            case "5":
                await CancelarTarefa(ct);
                break;
            case "6":
                await VisualizarRelatorios(ct);
                break;
            case "0":
                executando = false;
                Console.WriteLine("Até logo!");
                break;
            default:
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Opção inválida. Tente novamente.");
                Console.ResetColor();
                break;
        }

        if (executando && opcao != "0")
        {
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
            Console.Clear();
        }
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine("Operação cancelada.");
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Erro: {ex.Message}");
        Console.ResetColor();
    }
}

async Task ListarTarefas(CancellationToken ct)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("=== LISTAR TAREFAS ===");
    Console.ResetColor();

    var tarefas = await tarefaService.ObterTodasAsTarefasAsync(ct);

    if (tarefas.Count == 0)
    {
        Console.WriteLine("Nenhuma tarefa cadastrada.");
        return;
    }

    Console.WriteLine($"Total de tarefas: {tarefas.Count}");

    var taxa = tarefas.CalcularTaxaConclusao();
    Console.WriteLine($"Taxa de conclusão: {taxa:F2}%");
    Console.WriteLine();

    tarefas.TabelaFormatada();
}

async Task CriarTarefa(CancellationToken ct)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("=== CRIAR NOVA TAREFA ===");
    Console.ResetColor();

    Console.Write("Título: ");
    var titulo = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(titulo))
    {
        Console.WriteLine("Título não pode estar vazio.");
        return;
    }

    Console.Write("Descrição: ");
    var descricao = Console.ReadLine() ?? "";

    Console.WriteLine("Prioridade (1-Baixa, 2-Média, 3-Alta, 4-Urgente) [padrão: 2]: ");
    var prioridadeStr = Console.ReadLine() ?? "2";
    var prioridade = prioridadeStr switch
    {
        "1" => Prioridade.Baixa,
        "3" => Prioridade.Alta,
        "4" => Prioridade.Urgente,
        _ => Prioridade.Media
    };

    Console.Write("Data limite (dd/MM/yyyy) [deixe em branco para sem limite]: ");
    var dataStr = Console.ReadLine();
    DateTime? dataLimite = null;
    if (!string.IsNullOrWhiteSpace(dataStr) && DateTime.TryParseExact(dataStr, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out var data))
    {
        dataLimite = data;
    }

    Console.Write("Tags (separadas por vírgula) [opcional]: ");
    var tagsStr = Console.ReadLine() ?? "";
    var tags = tagsStr
        .Split(',', StringSplitOptions.RemoveEmptyEntries)
        .Select(t => t.Trim())
        .ToList();

    var tarefa = await tarefaService.CriarTarefaAsync(
        titulo,
        descricao,
        prioridade,
        dataLimite,
        tags,
        ct);

    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Tarefa criada com sucesso!");
    Console.ResetColor();
    Console.WriteLine();
    tarefa.ExibirFormatado();
}

async Task BuscarTarefas(CancellationToken ct)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("=== BUSCAR TAREFAS ===");
    Console.ResetColor();

    Console.WriteLine("Opções de busca:");
    Console.WriteLine("1 - Por status");
    Console.WriteLine("2 - Por prioridade");
    Console.WriteLine("3 - Por tag");
    Console.WriteLine("4 - Por título");
    Console.WriteLine("5 - Atrasadas");
    Console.WriteLine("6 - Próximas ao vencimento");

    Console.Write("Escolha uma opção: ");
    var opcao = Console.ReadLine() ?? "";

    List<TarefaItem>? resultado = null;

    switch (opcao)
    {
        case "1":
            Console.WriteLine("Status (1-Pendente, 2-EmAndamento, 3-Concluida, 4-Cancelada): ");
            var statusStr = Console.ReadLine();
            var status = statusStr switch
            {
                "1" => StatusTarefa.Pendente,
                "2" => StatusTarefa.EmAndamento,
                "3" => StatusTarefa.Concluida,
                "4" => StatusTarefa.Cancelada,
                _ => StatusTarefa.Pendente
            };
            resultado = await tarefaService.ObterTarefasPorStatusAsync(status, ct);
            break;

        case "2":
            Console.WriteLine("Prioridade (1-Baixa, 2-Média, 3-Alta, 4-Urgente): ");
            var prioridadeStr = Console.ReadLine();
            var prioridade = prioridadeStr switch
            {
                "1" => Prioridade.Baixa,
                "2" => Prioridade.Media,
                "3" => Prioridade.Alta,
                "4" => Prioridade.Urgente,
                _ => Prioridade.Media
            };
            resultado = await tarefaService.ObterTarefasPorPrioridadeAsync(prioridade, ct);
            break;

        case "3":
            Console.Write("Tag: ");
            var tag = Console.ReadLine() ?? "";
            resultado = await tarefaService.ObterTarefasPorTagAsync(tag, ct);
            break;

        case "4":
            Console.Write("Título: ");
            var titulo = Console.ReadLine() ?? "";
            resultado = await tarefaService.BuscarTarefasPorTituloAsync(titulo, ct);
            break;

        case "5":
            resultado = await tarefaService.ObterTarefasAtrasadasAsync(ct);
            break;

        case "6":
            resultado = await tarefaService.ObterTarefasProximasAoVencimentoAsync(ct);
            break;

        default:
            Console.WriteLine("Opção inválida.");
            return;
    }

    if (resultado?.Count == 0)
    {
        Console.WriteLine("Nenhuma tarefa encontrada.");
        return;
    }

    resultado?.TabelaFormatada();
}

async Task ConcluirTarefa(CancellationToken ct)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("=== MARCAR TAREFA COMO CONCLUÍDA ===");
    Console.ResetColor();

    var tarefas = await tarefaService.ObterTodasAsTarefasAsync(ct);

    if (tarefas.Count == 0)
    {
        Console.WriteLine("Nenhuma tarefa disponível.");
        return;
    }

    tarefas
        .Where(t => t.Status != StatusTarefa.Concluida && t.Status != StatusTarefa.Cancelada)
        .TabelaFormatada();

    Console.Write("ID da tarefa: ");
    var idStr = Console.ReadLine() ?? "";

    if (!Guid.TryParse(idStr, out var id))
    {
        Console.WriteLine("ID inválido.");
        return;
    }

    var tarefa = await tarefaService.ConcluirTarefaAsync(id, ct);
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Tarefa concluída!");
    Console.ResetColor();
    tarefa.ExibirFormatado();
}

async Task CancelarTarefa(CancellationToken ct)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("=== CANCELAR TAREFA ===");
    Console.ResetColor();

    var tarefas = await tarefaService.ObterTodasAsTarefasAsync(ct);

    if (tarefas.Count == 0)
    {
        Console.WriteLine("Nenhuma tarefa disponível.");
        return;
    }

    tarefas
        .Where(t => t.Status != StatusTarefa.Concluida && t.Status != StatusTarefa.Cancelada)
        .TabelaFormatada();

    Console.Write("ID da tarefa: ");
    var idStr = Console.ReadLine() ?? "";

    if (!Guid.TryParse(idStr, out var id))
    {
        Console.WriteLine("ID inválido.");
        return;
    }

    var tarefa = await tarefaService.CancelarTarefaAsync(id, ct);
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Tarefa cancelada!");
    Console.ResetColor();
    tarefa.ExibirFormatado();
}

async Task VisualizarRelatorios(CancellationToken ct)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("=== RELATÓRIOS ===");
    Console.ResetColor();

    Console.WriteLine("1 - Relatório de status");
    Console.WriteLine("2 - Relatório de prioridade");
    Console.WriteLine("3 - Relatório de tags");
    Console.WriteLine("4 - Métricas gerais");
    Console.WriteLine("5 - Relatório de vencimento");

    Console.Write("Escolha uma opção: ");
    var opcao = Console.ReadLine() ?? "";

    switch (opcao)
    {
        case "1":
            await ExibirRelatorioStatus(ct);
            break;
        case "2":
            await ExibirRelatorioPrioridade(ct);
            break;
        case "3":
            await ExibirRelatorioTags(ct);
            break;
        case "4":
            await ExibirMetricas(ct);
            break;
        case "5":
            await ExibirRelatorioVencimento(ct);
            break;
        default:
            Console.WriteLine("Opção inválida.");
            break;
    }
}

async Task ExibirRelatorioStatus(CancellationToken ct)
{
    Console.WriteLine();
    var relatorio = await relatorioService.RelatorioTarefasPorStatusAsync(ct);

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("=== RELATÓRIO POR STATUS ===");
    Console.ResetColor();

    Console.WriteLine($"Data: {relatorio.DataGeracao:dd/MM/yyyy HH:mm}");
    Console.WriteLine($"Total de tarefas: {relatorio.TotalTarefas}");
    Console.WriteLine($"Tarefas concluídas: {relatorio.TarefasConcluidas}");
    Console.WriteLine($"Taxa de conclusão: {relatorio.PercentualConclusao:F2}%");
    Console.WriteLine();

    foreach (var item in relatorio.Itens)
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine($"▶ {item.Status} ({item.Quantidade})");
        Console.ResetColor();

        foreach (var tarefa in item.Tarefas.Take(5))
        {
            Console.WriteLine($"  {tarefa.StatusEmoji()} {tarefa.Titulo}");
        }

        if (item.Tarefas.Count > 5)
            Console.WriteLine($"  ... e mais {item.Tarefas.Count - 5}");

        Console.WriteLine();
    }
}

async Task ExibirRelatorioPrioridade(CancellationToken ct)
{
    Console.WriteLine();
    var relatorio = await relatorioService.RelatorioTarefasPorPrioridadeAsync(ct);

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("=== RELATÓRIO POR PRIORIDADE ===");
    Console.ResetColor();

    Console.WriteLine($"Data: {relatorio.DataGeracao:dd/MM/yyyy HH:mm}");
    Console.WriteLine($"Total de tarefas: {relatorio.TotalTarefas}");
    Console.WriteLine($"Tarefas urgentes: {relatorio.TarefasUrgentes}");
    Console.WriteLine();

    foreach (var item in relatorio.Itens)
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine($"▶ {item.Prioridade} ({item.Quantidade})");
        Console.ResetColor();
        Console.WriteLine($"  Pendentes: {item.Pendentes} | Em andamento: {item.EmAndamento} | Concluídas: {item.Concluidas}");
        Console.WriteLine();
    }
}

async Task ExibirRelatorioTags(CancellationToken ct)
{
    Console.WriteLine();
    var relatorio = await relatorioService.RelatorioTarefasPorTagAsync(ct);

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("=== RELATÓRIO POR TAG ===");
    Console.ResetColor();

    Console.WriteLine($"Data: {relatorio.DataGeracao:dd/MM/yyyy HH:mm}");
    Console.WriteLine($"Total de tags: {relatorio.TotalTags}");
    Console.WriteLine($"Tarefas com tags: {relatorio.TotalTarefasComTags}");
    Console.WriteLine();

    foreach (var item in relatorio.Itens)
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine($"▶ {item.Tag} ({item.Quantidade} tarefas)");
        Console.ResetColor();
        Console.WriteLine($"  Taxa de conclusão: {item.TaxaConclusao:F2}%");
        Console.WriteLine();
    }
}

async Task ExibirMetricas(CancellationToken ct)
{
    Console.WriteLine();
    var relatorio = await relatorioService.RelatorioMetricasAsync(ct);

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("=== MÉTRICAS GERAIS ===");
    Console.ResetColor();

    Console.WriteLine($"Data: {relatorio.DataGeracao:dd/MM/yyyy HH:mm}");
    Console.WriteLine();
    Console.WriteLine($"Total de tarefas: {relatorio.TotalTarefas}");
    Console.WriteLine($"  ✅ Concluídas: {relatorio.TarefasConcluidas}");
    Console.WriteLine($"  ⏱️ Pendentes: {relatorio.TarefasPendentes}");
    Console.WriteLine($"  🔄 Em andamento: {relatorio.TarefasEmAndamento}");
    Console.WriteLine($"  ❌ Canceladas: {relatorio.TarefasCanceladas}");
    Console.WriteLine();
    Console.WriteLine($"Taxa de conclusão: {relatorio.PercentualConclusao:F2}%");
    Console.WriteLine($"Tarefas atrasadas: {relatorio.TarefasAtrasadas}");
    Console.WriteLine($"Próximas ao vencimento: {relatorio.TarefasProximasAoVencimento}");
    Console.WriteLine($"Tempo médio para conclusão: {relatorio.TempoMedioPAraConclusao.TotalDays:F1} dias");

    if (relatorio.TarefaComMaiorPrioridade != null)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Tarefa com maior prioridade não concluída:");
        Console.ResetColor();
        Console.WriteLine($"  {relatorio.TarefaComMaiorPrioridade.Resumo()}");
    }
}

async Task ExibirRelatorioVencimento(CancellationToken ct)
{
    Console.WriteLine();
    var relatorio = await relatorioService.RelatorioVencimentoAsync(ct);

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("=== RELATÓRIO DE VENCIMENTO ===");
    Console.ResetColor();

    Console.WriteLine($"Data: {relatorio.DataGeracao:dd/MM/yyyy HH:mm}");
    Console.WriteLine();

    if (relatorio.TarefasVencidas.Count > 0)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"⚠️  TAREFAS VENCIDAS ({relatorio.TotalVencidas})");
        Console.ResetColor();
        foreach (var tarefa in relatorio.TarefasVencidas)
        {
            Console.WriteLine($"  {tarefa.StatusEmoji()} {tarefa.Titulo} - Vencida em {tarefa.DataLimite:dd/MM/yyyy}");
        }
        Console.WriteLine();
    }

    if (relatorio.TarefasProximasAVencer.Count > 0)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"⏰ PRÓXIMAS A VENCER ({relatorio.TotalProximasAVencer})");
        Console.ResetColor();
        foreach (var tarefa in relatorio.TarefasProximasAVencer)
        {
            var dias = (tarefa.DataLimite!.Value - DateTime.Now).Days;
            Console.WriteLine($"  {tarefa.StatusEmoji()} {tarefa.Titulo} - Vence em {dias} dia(s)");
        }
        Console.WriteLine();
    }

    if (relatorio.TarefasSemDataLimite.Count > 0)
    {
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine($"ℹ️  SEM DATA LIMITE ({relatorio.TotalSemDataLimite})");
        Console.ResetColor();
        foreach (var tarefa in relatorio.TarefasSemDataLimite.Take(5))
        {
            Console.WriteLine($"  {tarefa.StatusEmoji()} {tarefa.Titulo}");
        }
        if (relatorio.TarefasSemDataLimite.Count > 5)
            Console.WriteLine($"  ... e mais {relatorio.TarefasSemDataLimite.Count - 5}");
        Console.WriteLine();
    }
}

void MostrarMenu()
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("╔════════════════════════════════════════╗");
    Console.WriteLine("║     GERENCIADOR DE TAREFAS ASYNC       ║");
    Console.WriteLine("║   Demonstração de C# Intermediário     ║");
    Console.WriteLine("╚════════════════════════════════════════╝");
    Console.ResetColor();
    Console.WriteLine();
    Console.WriteLine("1 - Listar tarefas");
    Console.WriteLine("2 - Criar nova tarefa");
    Console.WriteLine("3 - Buscar tarefas");
    Console.WriteLine("4 - Marcar tarefa como concluída");
    Console.WriteLine("5 - Cancelar tarefa");
    Console.WriteLine("6 - Visualizar relatórios");
    Console.WriteLine("0 - Sair");
    Console.WriteLine();
}

// Event Handlers para demonstrar o padrão de eventos

void MostrarNotificacaoTarefaCriada(object? sender, TaskManagerAsync.Events.TarefaEventArgs e)
{
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"✨ [EVENTO] Nova tarefa criada: {e.Tarefa.Titulo}");
    Console.ResetColor();
}

void MostrarNotificacaoTarefaConcluida(object? sender, TaskManagerAsync.Events.TarefaEventArgs e)
{
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"✅ [EVENTO] Tarefa concluída: {e.Tarefa.Titulo}");
    Console.ResetColor();
}

void MostrarNotificacaoTarefaCancelada(object? sender, TaskManagerAsync.Events.TarefaEventArgs e)
{
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine($"❌ [EVENTO] Tarefa cancelada: {e.Tarefa.Titulo}");
    Console.ResetColor();
}

void MostrarNotificacaoTarefaAtrasada(object? sender, TaskManagerAsync.Events.TarefaEventArgs e)
{
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"⚠️  [EVENTO] Tarefa atrasada: {e.Tarefa.Titulo}");
    Console.ResetColor();
}
