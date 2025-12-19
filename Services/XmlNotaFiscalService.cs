using System.Xml.Serialization;
using CredBr.Desafio.Models.DTOs;

namespace CredBr.Desafio.Services;

public class XmlNotaFiscalService : IXmlNotaFiscalService
{
    public NotaFiscalXmlDto? LerXml(string caminhoArquivo)
    {
        if (!File.Exists(caminhoArquivo))
            throw new FileNotFoundException($"Arquivo não encontrado: {caminhoArquivo}");

        try
        {
            var serializer = new XmlSerializer(typeof(NotaFiscalXmlDto));
            
            using var reader = new StreamReader(caminhoArquivo);
            var notaFiscal = (NotaFiscalXmlDto?)serializer.Deserialize(reader);
            
            return notaFiscal;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Erro ao ler arquivo XML: {ex.Message}", ex);
        }
    }

    public IEnumerable<NotaFiscalXmlDto> LerXmls(string diretorio)
    {
        if (!Directory.Exists(diretorio))
            throw new DirectoryNotFoundException($"Diretório não encontrado: {diretorio}");

        var arquivosXml = Directory.GetFiles(diretorio, "*.xml");
        var notasFiscais = new List<NotaFiscalXmlDto>();

        foreach (var arquivo in arquivosXml)
        {
            try
            {
                var notaFiscal = LerXml(arquivo);
                if (notaFiscal != null)
                    notasFiscais.Add(notaFiscal);
            }
            catch (Exception ex)
            {
                // Log do erro mas continua processando outros arquivos
                Console.WriteLine($"Erro ao processar arquivo {arquivo}: {ex.Message}");
            }
        }

        return notasFiscais;
    }
}

