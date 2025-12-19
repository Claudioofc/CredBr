using CredBr.Desafio.Services;
using Microsoft.AspNetCore.Mvc;

namespace CredBr.Desafio.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProcessamentoController : ControllerBase
{
    private readonly INotaFiscalService _notaFiscalService;
    private readonly ILogger<ProcessamentoController> _logger;

    public ProcessamentoController(
        INotaFiscalService notaFiscalService,
        ILogger<ProcessamentoController> logger)
    {
        _notaFiscalService = notaFiscalService;
        _logger = logger;
    }

    /// <summary>
    /// Processa todos os arquivos XML do diretório Xml e salva no banco de dados
    /// </summary>
    [HttpPost("processar-xmls")]
    public async Task<ActionResult> ProcessarXmls([FromQuery] string? diretorio = null)
    {
        try
        {
            var caminhoDiretorio = diretorio ?? Path.Combine(Directory.GetCurrentDirectory(), "Xml");
            
            if (!Directory.Exists(caminhoDiretorio))
            {
                return BadRequest($"Diretório não encontrado: {caminhoDiretorio}");
            }

            var notasFiscais = await _notaFiscalService.ProcessarXmlsAsync(caminhoDiretorio);
            
            return Ok(new
            {
                mensagem = "Processamento concluído com sucesso",
                quantidadeProcessada = notasFiscais.Count()
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar XMLs");
            return StatusCode(500, new { erro = ex.Message });
        }
    }
}

