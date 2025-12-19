using System.Globalization;
using CredBr.Desafio.Models;
using CredBr.Desafio.Models.DTOs;
using CredBr.Desafio.Validators;

namespace CredBr.Desafio.Services;

public class NotaFiscalService : INotaFiscalService
{
    private readonly INotaFiscalRepository _repository;
    private readonly IXmlNotaFiscalService _xmlService;

    public NotaFiscalService(INotaFiscalRepository repository, IXmlNotaFiscalService xmlService)
    {
        _repository = repository;
        _xmlService = xmlService;
    }

    public async Task<NotaFiscal> ProcessarEValidarXmlAsync(NotaFiscalXmlDto xmlDto)
    {
        // Validação
        var validacao = NotaFiscalValidator.Validar(xmlDto);
        if (!validacao.IsValid)
        {
            throw new ValidationException(string.Join("; ", validacao.Errors));
        }

        // Conversão para modelo de domínio
        var notaFiscal = ConverterParaNotaFiscal(xmlDto);

        // Persistência
        await _repository.AdicionarAsync(notaFiscal);
        
        return notaFiscal;
    }

    public async Task<IEnumerable<NotaFiscal>> ProcessarXmlsAsync(string diretorio)
    {
        var xmls = _xmlService.LerXmls(diretorio);
        var notasFiscais = new List<NotaFiscal>();

        foreach (var xml in xmls)
        {
            try
            {
                var notaFiscal = await ProcessarEValidarXmlAsync(xml);
                notasFiscais.Add(notaFiscal);
            }
            catch (Exception ex)
            {
                // Log do erro mas continua processando outros XMLs
                Console.WriteLine($"Erro ao processar XML: {ex.Message}");
            }
        }

        return notasFiscais;
    }

    private static NotaFiscal ConverterParaNotaFiscal(NotaFiscalXmlDto xmlDto)
    {
        return new NotaFiscal
        {
            Numero = xmlDto.Numero,
            CnpjPrestador = CnpjValidator.LimparCnpj(xmlDto.Prestador.CNPJ),
            CnpjTomador = CnpjValidator.LimparCnpj(xmlDto.Tomador.CNPJ),
            DataEmissao = DateTime.Parse(xmlDto.DataEmissao),
            DescricaoServico = xmlDto.Servico.Descricao,
            ValorTotal = decimal.Parse(xmlDto.Servico.Valor, CultureInfo.InvariantCulture)
        };
    }
}

public class ValidationException : Exception
{
    public ValidationException(string message) : base(message) { }
}

