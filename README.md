# TaskManager Async

Um projeto completo de gerenciador de tarefas em C# que demonstra os conceitos avançados de um curso intermediário de C#.

## O que o Projeto Demonstra

Este projeto é uma aplicação console interativa que implementa um gerenciador de tarefas e demonstrates os seguintes conceitos:

- **Delegates e Events**: Notificações assíncronas quando tarefas são criadas, concluídas ou canceladas
- **Generics**: Interface genérica `IRepositorio<T>` para persistência de dados
- **LINQ**: Filtragem, agrupamento e agregação de tarefas (GroupBy, OrderBy, Where, Select)
- **Async/Await**: Operações assíncronas em acesso a dados e serviços
- **CancellationToken**: Suporte para cancelamento de operações de longa duração
- **Pattern Matching**: Expressões de padrão para determinar ícones e textos de status
- **Records**: Uso de records para modelagem imutável de dados (`TarefaItem`)
- **Extension Methods**: Métodos de extensão para formatação de tabelas e conversão de dados
- **Semaphore**: Controle de concorrência para acesso thread-safe a arquivos

## Requisitos

- .NET 8.0 ou superior
- Sistema operacional: Windows, Linux ou macOS

## Como Executar

```bash
dotnet run
```

O aplicativo abrirá um menu interativo no console onde você pode:
1. Listar todas as tarefas
2. Criar uma nova tarefa
3. Buscar tarefas por filtros
4. Marcar tarefa como concluída
5. Cancelar uma tarefa
6. Visualizar relatórios
7. Sair da aplicação

As tarefas são persistidas em um arquivo JSON (`tarefas.json`) que é criado automaticamente.

## Estrutura do Projeto

```
TaskManagerAsync/
├── Models/
│   ├── Prioridade.cs          # Enum de prioridades
│   ├── StatusTarefa.cs        # Enum de status
│   └── TarefaItem.cs          # Record da tarefa
├── Events/
│   └── TarefaEventArgs.cs     # Argumentos para eventos
├── Services/
│   ├── IRepositorio.cs        # Interface genérica de repositório
│   ├── JsonRepositorio.cs     # Implementação com persistência JSON
│   ├── TarefaService.cs       # Lógica de negócio com eventos
│   └── RelatorioService.cs    # Serviço de relatórios com LINQ
├── Extensions/
│   ├── EnumerableExtensions.cs  # Métodos de extensão para IEnumerable
│   └── TarefaExtensions.cs      # Métodos de extensão para TarefaItem
├── Program.cs                 # Aplicação console interativa
├── TaskManagerAsync.csproj    # Arquivo de projeto
├── .gitignore                 # Exclusões Git
└── README.md                  # Este arquivo
```

## Funcionalidades Principais

### Gerenciamento de Tarefas
- Criar tarefas com título, descrição, prioridade e data limite
- Atualizar o status de tarefas
- Cancelar tarefas
- Visualizar todas as tarefas com status e prioridade
- Detectar tarefas atrasadas automaticamente

### Tagging
- Adicionar múltiplas tags a uma tarefa
- Filtrar tarefas por tags

### Relatórios
- Relatório de tarefas por status
- Relatório de tarefas por prioridade
- Relatório de tarefas por tag
- Métricas gerais (total, concluídas, pendentes, atrasadas)

### Eventos
- Notificações quando tarefas são criadas
- Notificações quando tarefas são concluídas
- Notificações quando tarefas são canceladas
- Detecção de tarefas atrasadas

## Conceitos de C# Avançados Utilizados

### Delegates e Events
```csharp
public event EventHandler<TarefaEventArgs>? TarefaCriada;
public event EventHandler<TarefaEventArgs>? TarefaConcluida;
```

### Generics
```csharp
public interface IRepositorio<T> where T : class
{
    Task<T?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    // ...
}
```

### LINQ
```csharp
var tarefasComFiltro = await _repositorio.BuscarAsync(
    t => t.Prioridade == prioridade && t.Status == StatusTarefa.Pendente,
    cancellationToken);
```

### Async/Await com CancellationToken
```csharp
public async Task<List<T>> ObterTodosAsync(CancellationToken cancellationToken = default)
{
    await _semaforo.WaitAsync(cancellationToken);
    try
    {
        // operações assíncronas
    }
    finally
    {
        _semaforo.Release();
    }
}
```

### Pattern Matching
```csharp
public static string StatusEmoji(this TarefaItem tarefa) => tarefa.Status switch
{
    StatusTarefa.Pendente => "⏱️",
    StatusTarefa.EmAndamento => "🔄",
    StatusTarefa.Concluida => "✅",
    StatusTarefa.Cancelada => "❌",
    _ => "?"
};
```

### Records
```csharp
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
    public bool EstaAtrasada =>
        Status != StatusTarefa.Concluida &&
        DataLimite.HasValue &&
        DataLimite < DateTime.Now;
}
```

## Extensibilidade

O projeto pode ser facilmente estendido:

- Implementar `IRepositorio<T>` com diferentes banco de dados (SQL, MongoDB, etc.)
- Adicionar novos tipos de relatórios
- Criar filtros LINQ mais complexos
- Implementar sincronização com serviços em nuvem

## Autor

Projeto educacional para o curso intermediário de C# - Destinodev

## Licença

Este projeto é fornecido como material educacional.
