using CredBr.Desafio.Data;
using CredBr.Desafio.Models;
using Microsoft.EntityFrameworkCore;

namespace CredBr.Desafio.Services;

public class NotaFiscalRepository : INotaFiscalRepository
{
    private readonly ApplicationDbContext _context;

    public NotaFiscalRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<NotaFiscal> AdicionarAsync(NotaFiscal notaFiscal)
    {
        _context.NotasFiscais.Add(notaFiscal);
        await _context.SaveChangesAsync();
        return notaFiscal;
    }

    public async Task<IEnumerable<NotaFiscal>> ObterTodasAsync()
    {
        return await _context.NotasFiscais
            .OrderByDescending(n => n.DataCadastro)
            .ToListAsync();
    }

    public async Task<NotaFiscal?> ObterPorIdAsync(int id)
    {
        return await _context.NotasFiscais.FindAsync(id);
    }
}

