using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TesteTecnicoMosten;
using TesteTecnicoMosten.Models;
using TesteTecnicoMosten.Repositories;

namespace TesteTecnicoMosten.Controllers
{
    public class FilmesController : Controller
    {
        private readonly IFilmeRepository _filmeRepository;

        public FilmesController(IFilmeRepository filmeRepository)
        {
            _filmeRepository = filmeRepository;
        }

        // GET: Filmes
        public async Task<IActionResult> Index()
        {
            return View(await _filmeRepository.Listar());
        }

        // GET: Filmes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var filme = await _filmeRepository.Selecionar(id);
            if (filme == null)
            {
                return NotFound();
            }

            return View(filme);
        }

        // GET: Filmes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Filmes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Titulo,Genero,Descricao")] Filme filme, [Bind("Imagem")] IFormFile imagem)
        {
            await _filmeRepository.Create(filme, imagem);
            return RedirectToAction(nameof(Index));
            
        }

        // GET: Filmes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var filme = await _filmeRepository.Selecionar(id);
            if (filme == null)
            {
                return NotFound();
            }
            return View(filme);
        }

        // POST: Filmes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Titulo,Genero,Descricao")] Filme filme, IFormFile imagem)
        {
            if (id != filme.Id)
            {
                return NotFound();
            }

            try
            {
                await _filmeRepository.Edit(id, filme, imagem);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _filmeRepository.FilmeExists(filme.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        
        }

        // GET: Filmes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var filme = await _filmeRepository.Selecionar(id);
            if (filme == null)
            {
                return NotFound();
            }

            return View(filme);
        }

        // POST: Filmes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _filmeRepository.DeleteConfirmed(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ActionName("Gostar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Gostar(int id)
        {
            await _filmeRepository.Gostar(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ActionName("NaoGostar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NaoGostar(int id)
        {
            await _filmeRepository.NaoGostar(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
