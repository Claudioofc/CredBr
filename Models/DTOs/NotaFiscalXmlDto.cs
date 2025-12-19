using System.Xml.Serialization;

namespace CredBr.Desafio.Models.DTOs;

[XmlRoot("NotaFiscal")]
public class NotaFiscalXmlDto
{
    [XmlElement("Numero")]
    public string Numero { get; set; } = string.Empty;
    
    [XmlElement("Prestador")]
    public PrestadorXmlDto Prestador { get; set; } = new();
    
    [XmlElement("Tomador")]
    public TomadorXmlDto Tomador { get; set; } = new();
    
    [XmlElement("DataEmissao")]
    public string DataEmissao { get; set; } = string.Empty;
    
    [XmlElement("Servico")]
    public ServicoXmlDto Servico { get; set; } = new();
}

public class PrestadorXmlDto
{
    [XmlElement("CNPJ")]
    public string CNPJ { get; set; } = string.Empty;
}

public class TomadorXmlDto
{
    [XmlElement("CNPJ")]
    public string CNPJ { get; set; } = string.Empty;
}

public class ServicoXmlDto
{
    [XmlElement("Descricao")]
    public string Descricao { get; set; } = string.Empty;
    
    [XmlElement("Valor")]
    public string Valor { get; set; } = string.Empty;
}

