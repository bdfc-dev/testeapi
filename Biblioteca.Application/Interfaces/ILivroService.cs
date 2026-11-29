using Biblioteca.Domain.Entities;

namespace Biblioteca.Application.Interfaces;

/// <summary>
/// O contrato do serviço de livros: define o que o serviço de livros sabe fazer.
/// </summary>
public interface ILivroService
{
    Task AdicionarAsync(Livro livro);

    Task<List<Livro>> ListarTodosAsync();

    Task<Livro?> BuscarPorIdAsync(int id);

    Task AtualizarAsync(Livro livro);

    Task ExcluirAsync(int id);
}