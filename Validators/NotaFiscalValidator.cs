using System.Globalization;
using CredBr.Desafio.Models.DTOs;

namespace CredBr.Desafio.Validators;

public static class NotaFiscalValidator
{
    public static ValidationResult Validar(NotaFiscalXmlDto notaFiscal)
    {
        var erros = new List<string>();

        // Validação de campos obrigatórios
        if (string.IsNullOrWhiteSpace(notaFiscal.Numero))
            erros.Add("Número da nota fiscal é obrigatório");

        // Permite CNPJs de exemplo em desenvolvimento (para os arquivos XML fornecidos)
        var permitirCnpjsExemplo = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development";

        if (notaFiscal.Prestador == null || string.IsNullOrWhiteSpace(notaFiscal.Prestador.CNPJ))
            erros.Add("CNPJ do prestador é obrigatório");
        else if (!CnpjValidator.IsValid(notaFiscal.Prestador.CNPJ, permitirCnpjsExemplo))
            erros.Add("CNPJ do prestador é inválido");

        if (notaFiscal.Tomador == null || string.IsNullOrWhiteSpace(notaFiscal.Tomador.CNPJ))
            erros.Add("CNPJ do tomador é obrigatório");
        else if (!CnpjValidator.IsValid(notaFiscal.Tomador.CNPJ, permitirCnpjsExemplo))
            erros.Add("CNPJ do tomador é inválido");

        if (string.IsNullOrWhiteSpace(notaFiscal.DataEmissao))
            erros.Add("Data de emissão é obrigatória");
        else if (!DateTime.TryParse(notaFiscal.DataEmissao, out _))
            erros.Add("Data de emissão está em formato inválido");

        if (notaFiscal.Servico == null || string.IsNullOrWhiteSpace(notaFiscal.Servico.Descricao))
            erros.Add("Descrição do serviço é obrigatória");

        if (notaFiscal.Servico == null || string.IsNullOrWhiteSpace(notaFiscal.Servico.Valor))
            erros.Add("Valor do serviço é obrigatório");
        else if (!decimal.TryParse(notaFiscal.Servico.Valor, NumberStyles.Number, CultureInfo.InvariantCulture, out var valor) || valor <= 0)
            erros.Add("Valor do serviço deve ser maior que zero");

        return new ValidationResult
        {
            IsValid = erros.Count == 0,
            Errors = erros
        };
    }
}

public class ValidationResult
{
    public bool IsValid { get; set; }
    public List<string> Errors { get; set; } = new();
}

