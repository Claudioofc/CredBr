using CredBr.Desafio.Models.DTOs;

namespace CredBr.Desafio.Services;

public interface IXmlNotaFiscalService
{
    NotaFiscalXmlDto? LerXml(string caminhoArquivo);
    IEnumerable<NotaFiscalXmlDto> LerXmls(string diretorio);
}

