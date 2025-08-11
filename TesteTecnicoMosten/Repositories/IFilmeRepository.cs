using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TesteTecnicoMosten.Models;

namespace TesteTecnicoMosten.Repositories
{
    public interface IFilmeRepository
    {
        public Task DeleteConfirmed(int id);
        public Task<bool> FilmeExists(int id);

        public Task NaoGostar(int id);
        public Task Gostar(int id);
        public Task<List<Filme>> Listar();
        public Task<Filme> Selecionar(int? id);
        public Task Create(Filme filme, IFormFile imagem);
        public Task Edit(int id, Filme filme, IFormFile imagem);
    }
}
