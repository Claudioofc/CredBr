using CredBr.Desafio.Models.DTOs;
using CredBr.Desafio.Services;
using Microsoft.AspNetCore.Mvc;

namespace CredBr.Desafio.Controllers;

[ApiController]
public class NotasFiscaisController : ControllerBase
{
    private readonly INotaFiscalRepository _repository;

    public NotasFiscaisController(INotaFiscalRepository repository)
    {
        _repository = repository;
    }

    /// <summary>
    /// Retorna todas as notas fiscais cadastradas
    /// </summary>
    [HttpGet("notas")]
    public async Task<ActionResult<IEnumerable<NotaFiscalDto>>> ObterTodas()
    {
        var notasFiscais = await _repository.ObterTodasAsync();
        
        var dtos = notasFiscais.Select(n => new NotaFiscalDto
        {
            Id = n.Id,
            Numero = n.Numero,
            CnpjPrestador = n.CnpjPrestador,
            CnpjTomador = n.CnpjTomador,
            DataEmissao = n.DataEmissao,
            DescricaoServico = n.DescricaoServico,
            ValorTotal = n.ValorTotal,
            DataCadastro = n.DataCadastro
        });

        return Ok(dtos);
    }

    /// <summary>
    /// Retorna uma nota fiscal específica por ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<NotaFiscalDto>> ObterPorId(int id)
    {
        var notaFiscal = await _repository.ObterPorIdAsync(id);
        
        if (notaFiscal == null)
            return NotFound();

        var dto = new NotaFiscalDto
        {
            Id = notaFiscal.Id,
            Numero = notaFiscal.Numero,
            CnpjPrestador = notaFiscal.CnpjPrestador,
            CnpjTomador = notaFiscal.CnpjTomador,
            DataEmissao = notaFiscal.DataEmissao,
            DescricaoServico = notaFiscal.DescricaoServico,
            ValorTotal = notaFiscal.ValorTotal,
            DataCadastro = notaFiscal.DataCadastro
        };

        return Ok(dto);
    }
}

