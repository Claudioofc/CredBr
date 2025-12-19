namespace CredBr.Desafio.Models.DTOs;

public class NotaFiscalDto
{
    public int Id { get; set; }
    public string Numero { get; set; } = string.Empty;
    public string CnpjPrestador { get; set; } = string.Empty;
    public string CnpjTomador { get; set; } = string.Empty;
    public DateTime DataEmissao { get; set; }
    public string DescricaoServico { get; set; } = string.Empty;
    public decimal ValorTotal { get; set; }
    public DateTime DataCadastro { get; set; }
}

