using CredBr.Desafio.Models;

namespace CredBr.Desafio.Services;

public interface INotaFiscalRepository
{
    Task<NotaFiscal> AdicionarAsync(NotaFiscal notaFiscal);
    Task<IEnumerable<NotaFiscal>> ObterTodasAsync();
    Task<NotaFiscal?> ObterPorIdAsync(int id);
}

