using System.ComponentModel.DataAnnotations;

namespace CredBr.Desafio.Models;

public class NotaFiscal
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public string Numero { get; set; } = string.Empty;
    
    [Required]
    [StringLength(14)]
    public string CnpjPrestador { get; set; } = string.Empty;
    
    [Required]
    [StringLength(14)]
    public string CnpjTomador { get; set; } = string.Empty;
    
    [Required]
    public DateTime DataEmissao { get; set; }
    
    [Required]
    public string DescricaoServico { get; set; } = string.Empty;
    
    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "O valor deve ser maior que zero")]
    public decimal ValorTotal { get; set; }
    
    public DateTime DataCadastro { get; set; } = DateTime.UtcNow;
}

