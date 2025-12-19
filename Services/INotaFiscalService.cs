using CredBr.Desafio.Models;
using CredBr.Desafio.Models.DTOs;

namespace CredBr.Desafio.Services;

public interface INotaFiscalService
{
    Task<NotaFiscal> ProcessarEValidarXmlAsync(NotaFiscalXmlDto xmlDto);
    Task<IEnumerable<NotaFiscal>> ProcessarXmlsAsync(string diretorio);
}

