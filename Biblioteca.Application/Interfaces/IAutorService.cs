using Biblioteca.Domain.Entities;

namespace Biblioteca.Application.Interfaces;

/// <summary>
/// O contrato do serviço de autores: define o que o serviço de autores sabe fazer.
/// </summary>
public interface IAutorService
{
    Task AdicionarAsync(Autor autor);

    Task<List<Autor>> ListarTodosAsync();

    Task<Autor?> BuscarPorIdAsync(int id);

    Task AtualizarAsync(Autor autor);

    Task ExcluirAsync(int id);

    Task<Autor?> BuscarPorIdComLivrosAsync(int id);
}