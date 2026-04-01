namespace TaskManagerAsync.Extensions;

using TaskManagerAsync.Models;

/// <summary>
/// Métodos de extensão para a classe TarefaItem.
/// Demonstra o uso de pattern matching em C# para converter enums em representações visuais.
/// </summary>
public static class TarefaExtensions
{
    /// <summary>
    /// Extension method que retorna um emoji representando o status da tarefa.
    /// Usa pattern matching (switch expression) para determinar o emoji apropriado.
    /// </summary>
    public static string StatusEmoji(this TarefaItem tarefa) => tarefa.Status switch
    {
        StatusTarefa.Pendente => "⏱️",
        StatusTarefa.EmAndamento => "🔄",
        StatusTarefa.Concluida => "✅",
        StatusTarefa.Cancelada => "❌",
        _ => "❓"
    };

    /// <summary>
    /// Extension method que retorna um emoji representando a prioridade da tarefa.
    /// </summary>
    public static string PrioridadeEmoji(this TarefaItem tarefa) => tarefa.Prioridade switch
    {
        Prioridade.Baixa => "↓",
        Prioridade.Media => "→",
        Prioridade.Alta => "↑",
        Prioridade.Urgente => "🔴",
        _ => "?"
    };

    /// <summary>
    /// Extension method que retorna o texto descritivo do status.
    /// Usa pattern matching para fornecer descrições humanizadas.
    /// </summary>
    public static string StatusTexto(this TarefaItem tarefa) => tarefa.Status switch
    {
        StatusTarefa.Pendente => "Aguardando início",
        StatusTarefa.EmAndamento => "Em execução",
        StatusTarefa.Concluida => "Finalizada",
        StatusTarefa.Cancelada => "Cancelada",
        _ => "Status desconhecido"
    };

    /// <summary>
    /// Extension method que retorna o texto descritivo da prioridade.
    /// </summary>
    public static string PrioridadeTexto(this TarefaItem tarefa) => tarefa.Prioridade switch
    {
        Prioridade.Baixa => "Baixa",
        Prioridade.Media => "Média",
        Prioridade.Alta => "Alta",
        Prioridade.Urgente => "URGENTE",
        _ => "Desconhecida"
    };

    /// <summary>
    /// Extension method que retorna uma cor apropriada para o status.
    /// </summary>
    public static ConsoleColor CorStatus(this TarefaItem tarefa) => tarefa.Status switch
    {
        StatusTarefa.Pendente => ConsoleColor.Yellow,
        StatusTarefa.EmAndamento => ConsoleColor.Blue,
        StatusTarefa.Concluida => ConsoleColor.Green,
        StatusTarefa.Cancelada => ConsoleColor.Red,
        _ => ConsoleColor.White
    };

    /// <summary>
    /// Extension method que retorna uma cor apropriada para a prioridade.
    /// </summary>
    public static ConsoleColor CorPrioridade(this TarefaItem tarefa) => tarefa.Prioridade switch
    {
        Prioridade.Urgente => ConsoleColor.Red,
        Prioridade.Alta => ConsoleColor.Yellow,
        Prioridade.Media => ConsoleColor.White,
        Prioridade.Baixa => ConsoleColor.Gray,
        _ => ConsoleColor.White
    };

    /// <summary>
    /// Extension method que retorna uma descrição completa da tarefa formatada.
    /// </summary>
    public static string DescricaoCompleta(this TarefaItem tarefa)
    {
        var descricao = $"{tarefa.StatusEmoji()} {tarefa.Titulo}\n";
        descricao += $"  Descrição: {tarefa.Descricao}\n";
        descricao += $"  Prioridade: {tarefa.PrioridadeTexto()} {tarefa.PrioridadeEmoji()}\n";
        descricao += $"  Status: {tarefa.StatusTexto()}\n";
        descricao += $"  Criada em: {tarefa.CriadoEm:dd/MM/yyyy HH:mm}\n";

        if (tarefa.ConcluidoEm.HasValue)
            descricao += $"  Concluída em: {tarefa.ConcluidoEm:dd/MM/yyyy HH:mm}\n";

        if (tarefa.DataLimite.HasValue)
        {
            descricao += $"  Data limite: {tarefa.DataLimite:dd/MM/yyyy HH:mm}\n";
            if (tarefa.EstaAtrasada)
                descricao += "  ⚠️ ATRASADA!\n";
        }
        else
        {
            descricao += "  Data limite: Sem data limite\n";
        }

        if (tarefa.Tags.Count > 0)
            descricao += $"  Tags: {string.Join(", ", tarefa.Tags)}\n";

        return descricao;
    }

    /// <summary>
    /// Extension method que retorna uma representação resumida da tarefa.
    /// </summary>
    public static string Resumo(this TarefaItem tarefa) =>
        $"{tarefa.StatusEmoji()} [{tarefa.PrioridadeTexto()}] {tarefa.Titulo}";

    /// <summary>
    /// Extension method que calcula quantos dias faltam para a data limite.
    /// Retorna valor negativo se estiver atrasada.
    /// </summary>
    public static int DiasAteVencimento(this TarefaItem tarefa)
    {
        if (!tarefa.DataLimite.HasValue)
            return int.MaxValue;

        var dias = (tarefa.DataLimite.Value - DateTime.Now).Days;
        return dias;
    }

    /// <summary>
    /// Extension method que indica se a tarefa vence em breve (próximos 3 dias).
    /// </summary>
    public static bool VenceEmBreve(this TarefaItem tarefa) =>
        tarefa.DiasAteVencimento() >= 0 && tarefa.DiasAteVencimento() <= 3;

    /// <summary>
    /// Extension method que retorna um indicador de urgência visual.
    /// </summary>
    public static string IndicadorUrgencia(this TarefaItem tarefa) =>
        tarefa switch
        {
            // Pattern matching com múltiplas condições
            var t when t.Prioridade == Prioridade.Urgente && t.Status != StatusTarefa.Concluida
                => "🔴🔴🔴 MÁXIMA URGÊNCIA",
            var t when t.EstaAtrasada
                => "⚠️ ATRASADA",
            var t when t.VenceEmBreve()
                => "⏰ PRÓXIMA AO VENCIMENTO",
            var t when t.Status == StatusTarefa.Pendente && t.Prioridade >= Prioridade.Alta
                => "⬆️ ALTA PRIORIDADE",
            var t when t.Status == StatusTarefa.Concluida
                => "✅ CONCLUÍDA",
            _ => "ℹ️ Normal"
        };

    /// <summary>
    /// Extension method que formata a tarefa para exibição em console com cores.
    /// </summary>
    public static void ExibirFormatado(this TarefaItem tarefa)
    {
        Console.ForegroundColor = tarefa.CorStatus();
        Console.Write($"{tarefa.StatusEmoji()} ");
        Console.ResetColor();

        Console.Write($"{tarefa.Titulo}");

        if (tarefa.EstaAtrasada)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write(" ⚠️ ATRASADA");
            Console.ResetColor();
        }

        Console.WriteLine();

        Console.WriteLine($"  {tarefa.Descricao}");

        Console.ForegroundColor = tarefa.CorPrioridade();
        Console.Write($"  Prioridade: {tarefa.PrioridadeTexto()}");
        Console.ResetColor();

        if (tarefa.DataLimite.HasValue)
        {
            Console.Write($" | Data limite: {tarefa.DataLimite:dd/MM/yyyy}");
            var dias = tarefa.DiasAteVencimento();
            if (dias < 0)
                Console.WriteLine($" ({-dias} dias atrasada)");
            else if (dias == 0)
                Console.WriteLine(" (vence hoje)");
            else
                Console.WriteLine($" (em {dias} dias)");
        }
        else
        {
            Console.WriteLine();
        }

        if (tarefa.Tags.Count > 0)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"  Tags: {string.Join(", ", tarefa.Tags)}");
            Console.ResetColor();
        }
    }

    /// <summary>
    /// Extension method que retorna verdadeiro se a tarefa pode ser concluída.
    /// (Não pode concluir se já está concluída ou cancelada)
    /// </summary>
    public static bool PodeSerConcluida(this TarefaItem tarefa) =>
        tarefa.Status != StatusTarefa.Concluida && tarefa.Status != StatusTarefa.Cancelada;

    /// <summary>
    /// Extension method que retorna verdadeiro se a tarefa pode ser cancelada.
    /// </summary>
    public static bool PodeSerCancelada(this TarefaItem tarefa) =>
        tarefa.Status != StatusTarefa.Concluida && tarefa.Status != StatusTarefa.Cancelada;

    /// <summary>
    /// Extension method que retorna verdadeiro se a tarefa pode ser iniciada.
    /// </summary>
    public static bool PodeSerIniciada(this TarefaItem tarefa) =>
        tarefa.Status == StatusTarefa.Pendente;
}
