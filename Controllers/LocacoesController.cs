using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LocadoraCarros.Data;
using LocadoraCarros.Models;
using Microsoft.AspNetCore.Authorization;

namespace LocadoraCarros.Controllers
{
    public class LocacoesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LocacoesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Locacoes
        [Authorize]
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Locacoes.Include(l => l.Usuario).Include(l => l.Veiculo);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Locacoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var locacao = await _context.Locacoes
                .Include(l => l.Usuario)
                .Include(l => l.Veiculo)
                .FirstOrDefaultAsync(m => m.LocacaoId == id);
            if (locacao == null)
            {
                return NotFound();
            }

            return View(locacao);
        }

        // GET: Locacoes/Create
        public IActionResult Create()
        {
            ViewData["UsuarioId"] = new SelectList(_context.Users, "Id", "UserName");
            ViewData["VeiculoId"] = new SelectList(_context.Veiculos, "VeiculoId", "Modelo");

            ViewData["Status"] = new SelectList(new List<string> {"Pendente", "Aprovado", "Rejeitada", "Finalizado" });
            return View();
        }

        // POST: Locacoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("LocacaoId,DataInicio,DataFim,Status,VeiculoId,UsuarioId")] Locacao locacao)
        {

            if (ModelState.IsValid)
            {
                var veiculo = await _context.Veiculos.FindAsync(locacao.VeiculoId);
   
                if(veiculo == null || !veiculo.Disponivel)
                {
                    ModelState.AddModelError("", "Veículo não disponível para locação!");
                    return View(locacao);
                }

                TimeSpan diferenca = locacao.DataFim - locacao.DataInicio;
                var dias = diferenca.Days;
                if(dias <= 1)
                {
                    dias = 1;
                }

                locacao.ValorTotal = dias * veiculo.ValorDiaria;

                veiculo.Disponivel = false;
                _context.Update(veiculo);
                _context.Add(locacao);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["UsuarioId"] = new SelectList(_context.Users, "Id", "UserName", locacao.UsuarioId);
            ViewData["VeiculoId"] = new SelectList(_context.Veiculos, "VeiculoId", "Modelo", locacao.VeiculoId);
            return View(locacao);
        }

        // GET: Locacoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var locacao = await _context.Locacoes.FindAsync(id);
            if (locacao == null)
            {
                return NotFound();
            }
            ViewData["UsuarioId"] = new SelectList(_context.Users, "Id", "UserName", locacao.UsuarioId);
            ViewData["VeiculoId"] = new SelectList(_context.Veiculos, "VeiculoId", "Modelo", locacao.VeiculoId);
            return View(locacao);
        }

        // POST: Locacoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("LocacaoId,DataInicio,DataFim,ValorTotal,Status,VeiculoId,UsuarioId")] Locacao locacao)
        {
            if (id != locacao.LocacaoId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(locacao);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LocacaoExists(locacao.LocacaoId))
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
            ViewData["UsuarioId"] = new SelectList(_context.Users, "Id", "UserName", locacao.UsuarioId);
            ViewData["VeiculoId"] = new SelectList(_context.Veiculos, "VeiculoId", "Modelo", locacao.VeiculoId);
            return View(locacao);
        }

        // GET: Locacoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var locacao = await _context.Locacoes
                .Include(l => l.Usuario)
                .Include(l => l.Veiculo)
                .FirstOrDefaultAsync(m => m.LocacaoId == id);
            if (locacao == null)
            {
                return NotFound();
            }

            return View(locacao);
        }

        // POST: Locacoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var locacao = await _context.Locacoes.FindAsync(id);
            if (locacao != null)
            {
                _context.Locacoes.Remove(locacao);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool LocacaoExists(int id)
        {
            return _context.Locacoes.Any(e => e.LocacaoId == id);
        }
    }
}
