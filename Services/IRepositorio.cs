namespace TaskManagerAsync.Services;

/// <summary>
/// Interface genérica que define o contrato para um repositório de dados.
/// Demonstra o uso de Generics em C# com constrain where T : class.
/// Todos os métodos são assíncronos e suportam CancellationToken.
/// </summary>
/// <typeparam name="T">O tipo de entidade gerenciada pelo repositório</typeparam>
public interface IRepositorio<T> where T : class
{
    /// <summary>
    /// Obtém todas as entidades do repositório de forma assíncrona.
    /// </summary>
    /// <param name="cancellationToken">Token para cancelamento da operação</param>
    /// <returns>Lista de todas as entidades</returns>
    Task<List<T>> ObterTodosAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtém uma entidade específica pelo seu identificador de forma assíncrona.
    /// </summary>
    /// <param name="id">O identificador da entidade</param>
    /// <param name="cancellationToken">Token para cancelamento da operação</param>
    /// <returns>A entidade encontrada ou null se não existir</returns>
    Task<T?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Busca entidades que satisfazem um predicado específico de forma assíncrona.
    /// Demonstra o uso de Func<T, bool> (delegate) para filtros customizados.
    /// </summary>
    /// <param name="predicado">Função que define o critério de busca</param>
    /// <param name="cancellationToken">Token para cancelamento da operação</param>
    /// <returns>Lista de entidades que satisfazem o predicado</returns>
    Task<List<T>> BuscarAsync(Func<T, bool> predicado, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adiciona uma nova entidade ao repositório de forma assíncrona.
    /// </summary>
    /// <param name="entidade">A entidade a ser adicionada</param>
    /// <param name="cancellationToken">Token para cancelamento da operação</param>
    /// <returns>A entidade adicionada com qualquer campo gerado automaticamente preenchido</returns>
    Task<T> AdicionarAsync(T entidade, CancellationToken cancellationToken = default);

    /// <summary>
    /// Atualiza uma entidade existente de forma assíncrona.
    /// </summary>
    /// <param name="entidade">A entidade com os dados atualizados</param>
    /// <param name="cancellationToken">Token para cancelamento da operação</param>
    /// <returns>A entidade atualizada</returns>
    Task<T> AtualizarAsync(T entidade, CancellationToken cancellationToken = default);

    /// <summary>
    /// Remove uma entidade do repositório de forma assíncrona.
    /// </summary>
    /// <param name="id">O identificador da entidade a ser removida</param>
    /// <param name="cancellationToken">Token para cancelamento da operação</param>
    /// <returns>True se a entidade foi removida, false se não existia</returns>
    Task<bool> RemoverAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Conta o número total de entidades no repositório de forma assíncrona.
    /// </summary>
    /// <param name="cancellationToken">Token para cancelamento da operação</param>
    /// <returns>O número de entidades no repositório</returns>
    Task<int> ContarAsync(CancellationToken cancellationToken = default);
}
