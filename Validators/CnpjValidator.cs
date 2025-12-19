using System.Text.RegularExpressions;

namespace CredBr.Desafio.Validators;

public static class CnpjValidator
{
    private static readonly Regex CnpjRegex = new(@"^\d{14}$", RegexOptions.Compiled);

    public static bool IsValid(string? cnpj, bool permitirCnpjsExemplo = false)
    {
        if (string.IsNullOrWhiteSpace(cnpj))
            return false;

        // Remove caracteres não numéricos
        var cnpjLimpo = Regex.Replace(cnpj, @"[^\d]", "");

        // Verifica se tem 14 dígitos
        if (!CnpjRegex.IsMatch(cnpjLimpo))
            return false;

        // Em modo de desenvolvimento, permite CNPJs de exemplo apenas com validação de formato
        if (permitirCnpjsExemplo)
            return true;

        // Validação rigorosa dos dígitos verificadores
        return ValidarDigitosVerificadores(cnpjLimpo);
    }

    private static bool ValidarDigitosVerificadores(string cnpj)
    {
        if (cnpj.Length != 14)
            return false;

        // Verifica se todos os dígitos são iguais (CNPJ inválido)
        if (cnpj.All(c => c == cnpj[0]))
            return false;

        var multiplicadores1 = new[] { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
        var multiplicadores2 = new[] { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

        // Valida primeiro dígito verificador
        var soma = 0;
        for (int i = 0; i < 12; i++)
        {
            soma += int.Parse(cnpj[i].ToString()) * multiplicadores1[i];
        }

        var resto = soma % 11;
        var digito1 = resto < 2 ? 0 : 11 - resto;

        if (digito1 != int.Parse(cnpj[12].ToString()))
            return false;

        // Valida segundo dígito verificador
        soma = 0;
        for (int i = 0; i < 13; i++)
        {
            soma += int.Parse(cnpj[i].ToString()) * multiplicadores2[i];
        }

        resto = soma % 11;
        var digito2 = resto < 2 ? 0 : 11 - resto;

        return digito2 == int.Parse(cnpj[13].ToString());
    }

    public static string LimparCnpj(string? cnpj)
    {
        if (string.IsNullOrWhiteSpace(cnpj))
            return string.Empty;

        return Regex.Replace(cnpj, @"[^\d]", "");
    }
}

