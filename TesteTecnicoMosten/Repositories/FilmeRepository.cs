
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TesteTecnicoMosten.Models;

namespace TesteTecnicoMosten.Repositories
{
    public class FilmeRepository : IFilmeRepository
    {
        private readonly FilmeContext _context;
        public FilmeRepository(FilmeContext context) { _context = context; }

        public async Task DeleteConfirmed(int id)
        {

            var filme = await _context.Filmes.FindAsync(id);
            if (filme != null)
            {
                _context.Filmes.Remove(filme);
            }

            await _context.SaveChangesAsync();
        }

        public async Task<bool> FilmeExists(int id)
        {
            return await _context.Filmes.AnyAsync(e => e.Id == id);
        }

        public async Task NaoGostar(int id)
        {
            var filme = await _context.Filmes.FindAsync(id);
            if (filme == null) return;

            filme.NaoGostei++;
            await _context.SaveChangesAsync();
        }

        public async Task Gostar(int id)
        {
            var filme = await _context.Filmes.FindAsync(id);
            if (filme == null) return;


            filme.Gostei++;
            await _context.SaveChangesAsync();
        }

        public async Task<List<Filme>> Listar()
        {
            return await _context.Filmes.ToListAsync();
        }

        public async Task<Filme> Selecionar(int? id)
        {
            return await _context.Filmes.FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task Create(Filme filme, IFormFile Imagem)
        {
            if (Imagem != null && Imagem.Length > 0)
            {
                using (var ms = new MemoryStream())
                {
                    await Imagem.CopyToAsync(ms);
                    filme.Imagem = ms.ToArray(); // Converte a imagem para byte[]
                }
            }

            filme.Gostei = 0;
            filme.NaoGostei = 0;

            await _context.AddAsync(filme);
            await _context.SaveChangesAsync();
        }

        public async Task Edit(int id, Filme filme, IFormFile imagem)
        {
           
            var filmeOrig = await _context.Filmes.FindAsync(id);

            filmeOrig.Titulo = filme.Titulo;
            filmeOrig.Genero = filme.Genero;
            filmeOrig.Descricao = filme.Descricao;

            if (imagem != null && imagem.Length > 0)
            {
                using (var ms = new MemoryStream())
                {
                    await imagem.CopyToAsync(ms);
                    filmeOrig.Imagem = ms.ToArray(); // Converte a imagem para byte[]
                }
            }
            await _context.SaveChangesAsync();  
        }
    }
}
