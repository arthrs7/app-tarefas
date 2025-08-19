using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using app_tarefas.Data;
using app_tarefas.Models;
using app_tarefas.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

namespace app_tarefas.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, ILogger<HomeController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var hoje = DateTime.Today;
            var proximos7dias = hoje.AddDays(7);

            var tarefas = await _context.Tarefas
                                        .Include(t => t.Tipo)
                                        .Where(t => t.UsuarioId == user.Id) // Supondo que você adicione UsuarioId à Tarefa
                                        .ToListAsync();

            var viewModel = new DashboardViewModel
            {
                NomeDeExibicao = user.NomeDeExibicao ?? user.UserName,
                TarefasParaHoje = tarefas.Count(t => t.DataConclusao.HasValue && t.DataConclusao.Value.Date == hoje && !t.Concluida),
                TarefasAtrasadas = tarefas.Count(t => t.DataConclusao.HasValue && t.DataConclusao.Value.Date < hoje && !t.Concluida),
                TarefasProximos7Dias = tarefas.Count(t => t.DataConclusao.HasValue && t.DataConclusao.Value.Date > hoje && t.DataConclusao.Value.Date <= proximos7dias && !t.Concluida),
                TarefasConcluidas = tarefas.Count(t => t.Concluida),
                ListaTarefasRecentes = tarefas.Where(t => !t.Concluida).OrderBy(t => t.DataConclusao).Take(5).ToList(),
                TarefasPorTipo = tarefas.Where(t => t.Tipo != null).GroupBy(t => t.Tipo.Nome).ToDictionary(g => g.Key, g => g.Count())
            };

            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
