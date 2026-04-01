namespace TaskManagerAsync.Extensions;

using TaskManagerAsync.Models;

/// <summary>
/// Métodos de extensão para IEnumerable.
/// Demonstra extension methods que estendem funcionalidades de tipos existentes.
/// </summary>
public static class EnumerableExtensions
{
    /// <summary>
    /// Extension method que formata uma coleção de tarefas como uma tabela no console.
    /// </summary>
    public static void TabelaFormatada(this IEnumerable<TarefaItem> tarefas)
    {
        var lista = tarefas.ToList();

        if (lista.Count == 0)
        {
            Console.WriteLine("  Nenhuma tarefa encontrada.");
            return;
        }

        // Definir larguras das colunas
        const int colId = 36;
        const int colTitulo = 25;
        const int colStatus = 15;
        const int colPrioridade = 12;
        const int colLimite = 16;

        // Cabeçalho
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"{"ID",-colId} | {"Título",-colTitulo} | {"Status",-colStatus} | {"Prioridade",-colPrioridade} | {"Data Limite",-colLimite}");
        Console.WriteLine(new string('-', colId + colTitulo + colStatus + colPrioridade + colLimite + 12));
        Console.ResetColor();

        // Linhas
        foreach (var tarefa in lista)
        {
            var statusTexto = tarefa.Status.ToString();
            var prioridadeTexto = tarefa.Prioridade.ToString();
            var limiteTexto = tarefa.DataLimite?.ToString("dd/MM/yyyy") ?? "Sem limite";
            var idTexto = tarefa.Id.ToString();

            // Colorir de acordo com status
            var corStatus = tarefa.Status switch
            {
                StatusTarefa.Pendente => ConsoleColor.Yellow,
                StatusTarefa.EmAndamento => ConsoleColor.Blue,
                StatusTarefa.Concluida => ConsoleColor.Green,
                StatusTarefa.Cancelada => ConsoleColor.Red,
                _ => ConsoleColor.White
            };

            // Colorir de acordo com prioridade
            var corPrioridade = tarefa.Prioridade switch
            {
                Prioridade.Urgente => ConsoleColor.Red,
                Prioridade.Alta => ConsoleColor.Yellow,
                Prioridade.Media => ConsoleColor.White,
                Prioridade.Baixa => ConsoleColor.Gray,
                _ => ConsoleColor.White
            };

            // Adicionar ícone de atrasada
            var atrasadaIndicador = tarefa.EstaAtrasada ? "⚠️ " : "  ";

            Console.Write(atrasadaIndicador);
            Console.Write($"{idTexto,-colId} | ");
            Console.Write($"{TruncateString(tarefa.Titulo, colTitulo - 2),-colTitulo} | ");

            Console.ForegroundColor = corStatus;
            Console.Write($"{statusTexto,-colStatus}");
            Console.ResetColor();

            Console.Write(" | ");

            Console.ForegroundColor = corPrioridade;
            Console.Write($"{prioridadeTexto,-colPrioridade}");
            Console.ResetColor();

            Console.Write(" | ");
            Console.WriteLine($"{limiteTexto,-colLimite}");
        }

        Console.WriteLine();
    }

    /// <summary>
    /// Extension method que agrupa tarefas por um seletor e exibe o resultado formatado.
    /// </summary>
    public static void ExibirAgrupado<TChave>(
        this IEnumerable<TarefaItem> tarefas,
        Func<TarefaItem, TChave> seletor,
        string nomeDaAgrupacao)
    {
        var grupos = tarefas.GroupBy(seletor).ToList();

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"=== AGRUPADO POR {nomeDaAgrupacao.ToUpper()} ===");
        Console.ResetColor();

        foreach (var grupo in grupos)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"► {grupo.Key}");
            Console.ResetColor();

            var tarefasDoGrupo = grupo.ToList();
            foreach (var tarefa in tarefasDoGrupo)
            {
                var statusEmoji = tarefa.Status switch
                {
                    StatusTarefa.Pendente => "⏱️",
                    StatusTarefa.EmAndamento => "🔄",
                    StatusTarefa.Concluida => "✅",
                    StatusTarefa.Cancelada => "❌",
                    _ => "❓"
                };

                var atrasada = tarefa.EstaAtrasada ? " ⚠️ ATRASADA" : "";
                Console.WriteLine($"  {statusEmoji} {tarefa.Titulo}{atrasada}");
            }

            Console.WriteLine($"  ({tarefasDoGrupo.Count} tarefa(s))");
        }

        Console.WriteLine();
    }

    /// <summary>
    /// Extension method que retorna as tarefas ordenadas por prioridade (descendente) e depois por data de criação.
    /// </summary>
    public static IEnumerable<TarefaItem> OrdenadaPorPrioridadeEData(this IEnumerable<TarefaItem> tarefas) =>
        tarefas
            .OrderByDescending(t => t.Prioridade)
            .ThenByDescending(t => t.CriadoEm);

    /// <summary>
    /// Extension method que filtra apenas tarefas não concluídas.
    /// </summary>
    public static IEnumerable<TarefaItem> ApenasAtivas(this IEnumerable<TarefaItem> tarefas) =>
        tarefas.Where(t => t.Status != StatusTarefa.Concluida && t.Status != StatusTarefa.Cancelada);

    /// <summary>
    /// Extension method que retorna o número de tarefas por status.
    /// </summary>
    public static Dictionary<StatusTarefa, int> ContagemPorStatus(this IEnumerable<TarefaItem> tarefas) =>
        tarefas
            .GroupBy(t => t.Status)
            .ToDictionary(g => g.Key, g => g.Count());

    /// <summary>
    /// Extension method que retorna o número de tarefas por prioridade.
    /// </summary>
    public static Dictionary<Prioridade, int> ContagemPorPrioridade(this IEnumerable<TarefaItem> tarefas) =>
        tarefas
            .GroupBy(t => t.Prioridade)
            .ToDictionary(g => g.Key, g => g.Count());

    /// <summary>
    /// Extension method que calcula a taxa de conclusão.
    /// </summary>
    public static double CalcularTaxaConclusao(this IEnumerable<TarefaItem> tarefas)
    {
        var lista = tarefas.ToList();
        if (lista.Count == 0)
            return 0;

        var concluidas = lista.Count(t => t.Status == StatusTarefa.Concluida);
        return (concluidas * 100.0) / lista.Count;
    }

    /// <summary>
    /// Trunca uma string para um tamanho máximo.
    /// </summary>
    private static string TruncateString(string str, int maxLength) =>
        str.Length <= maxLength ? str : str[..(maxLength - 3)] + "...";
}
