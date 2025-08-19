using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using app_tarefas.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using app_tarefas.Models;

namespace app_tarefas.Controllers
{
    [Authorize]
    public class TarefasController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public TarefasController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Tarefas
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var tarefasDoUsuario = await _context.Tarefas
                .Include(t => t.Tipo)
                .Where(t => t.UsuarioId == userId)
                .ToListAsync();
            return View(tarefasDoUsuario);
        }

        // GET: Tarefas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var tarefa = await _context.Tarefas.Include(t => t.Tipo).FirstOrDefaultAsync(m => m.Id == id);
            if (tarefa == null) return NotFound();
            return View(tarefa);
        }

        // GET: Tarefas/Create
        public IActionResult Create()
        {
            // CORREÇÃO: Envia a lista de Tipos para o formulário
            ViewData["TipoId"] = new SelectList(_context.Tipos, "Id", "Nome");
            return View();
        }

        // POST: Tarefas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nome,Descricao,TipoId,DataConclusao")] Tarefa tarefa)
        {
            tarefa.UsuarioId = _userManager.GetUserId(User);
            tarefa.DataCriacao = DateTime.Now;
            tarefa.Status = StatusTarefa.AFazer;

            // Remove a validação do UsuarioId e Tipo, pois já estamos tratando deles
            ModelState.Remove("UsuarioId");
            ModelState.Remove("Tipo");

            if (ModelState.IsValid)
            {
                _context.Add(tarefa);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["TipoId"] = new SelectList(_context.Tipos, "Id", "Nome", tarefa.TipoId);
            return View(tarefa);
        }

        // GET: Tarefas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var tarefa = await _context.Tarefas.FindAsync(id);
            if (tarefa == null || tarefa.UsuarioId != _userManager.GetUserId(User))
                return Forbid();
            
            // CORREÇÃO: Envia a lista de Tipos para o formulário
            ViewData["TipoId"] = new SelectList(_context.Tipos, "Id", "Nome", tarefa.TipoId);
            return View(tarefa);
        }

        // POST: Tarefas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nome,Descricao,TipoId,Status,DataConclusao,Concluida,UsuarioId,DataCriacao")] Tarefa tarefa)
        {
            if (id != tarefa.Id) return NotFound();
            if (tarefa.UsuarioId != _userManager.GetUserId(User)) return Forbid();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tarefa);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TarefaExists(tarefa.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["TipoId"] = new SelectList(_context.Tipos, "Id", "Nome", tarefa.TipoId);
            return View(tarefa);
        }

        // GET: Tarefas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var tarefa = await _context.Tarefas
                .Include(t => t.Tipo)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (tarefa == null || tarefa.UsuarioId != _userManager.GetUserId(User)) return NotFound();
            return View(tarefa);
        }

        // POST: Tarefas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tarefa = await _context.Tarefas.FindAsync(id);
            if (tarefa != null && tarefa.UsuarioId == _userManager.GetUserId(User))
            {
                _context.Tarefas.Remove(tarefa);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> AtualizarStatus(int tarefaId, StatusTarefa novoStatus)
        {
            var tarefa = await _context.Tarefas.FindAsync(tarefaId);
            if (tarefa == null || tarefa.UsuarioId != _userManager.GetUserId(User)) return NotFound();

            tarefa.Status = novoStatus;
            tarefa.Concluida = (novoStatus == StatusTarefa.Concluida);
            
            _context.Update(tarefa);
            await _context.SaveChangesAsync();
            return Ok();
        }

        private bool TarefaExists(int id)
        {
            return _context.Tarefas.Any(e => e.Id == id);
        }
    }
}