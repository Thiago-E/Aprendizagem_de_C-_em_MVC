using CadAluno.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace CadAluno.Controllers
{
   
    public class AlunoController : Controller
    {
        private readonly ILogger<AlunoController> _logger;

        public AlunoController(ILogger<AlunoController> logger)
        {
            _logger = logger;
        }

        // private static List<Aluno> Alunos = new  List<Aluno>
        // {
        //     new Aluno{ID = 1,Nome = "Thiago Moura", idade = 17},
        //     new Aluno{ID = 2,Nome = "Murilo Crevelaro", idade = 17},
        //     new Aluno{ID = 3,Nome = "Felipe Gonçalves", idade = 17},
        //     new Aluno{ID = 4,Nome = "James Ribeiro", idade = 16},
        //     new Aluno{ID = 5,Nome = "Lucas Marinheiro", idade = 16}
        // };

        private readonly CadAlunoContext _context;

        private readonly ILogger<AlunoController> _Logger;

        public AlunoController (ILogger<AlunoController> logger, CadAlunoContext context)
        {
            _logger = logger;
            _context = context;
        }

        // public IActionResult Index()
        // {
        //     return View(Alunos);
        // }

        public async Task<IActionResult> Index()
        {
            var Alunos = await _context.Alunos.ToListAsync();
            return View();
        }

        public async Task<IActionResult> Create(Aluno aluno)
        {
            _context.Add(aluno);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}