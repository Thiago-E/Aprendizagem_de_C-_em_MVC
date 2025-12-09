using CadAluno.Models;
using Microsoft.AspNetCore.Mvc;

namespace CadAluno.Controllers
{
    public class FrutasController : Controller
    {
        private readonly ILogger<FrutasController> _logger;

        public readonly CadAlunoContext _context;

        public FrutasController(ILogger<FrutasController> logger, CadAlunoContext context)
        {
            _logger = logger;
            _context = context;
        }

        // Criar uma lista de Frutas
        // private static List<Fruta> frutas = new List<Fruta>
        // {
        //     new Fruta{ id = 1, Nome = "Maça" , Cor = "Vermelha", Categoria ="Tropical"},
        //     new Fruta{ id = 2, Nome = "Banana" , Cor = "Amarela", Categoria ="Tropical"},
        //     new Fruta{ id = 3, Nome = "Uva" , Cor = "Roxa", Categoria = "Tropical"},
        //     new Fruta{ id = 3, Nome = "Limão" , Cor = "Verde", Categoria = "Citrica"},
        //     new Fruta{ id = 3, Nome = "Abacaxi" , Cor = "Amarela", Categoria = "Citrica"},
        // };

        public async Task<IActionResult> Index()
        {
            var frutas = await _context.Fruta.ToListAsync();
            return View(frutas);
        }
        
        public IActionResult Create()
        {
            return View();
        }

        public IActionResult Create(Fruta fruta)
        {
            // //salvar no array
            // fruta.id = frutas.Max(f => f.id) + 1;
            // //salvar no array
            // frutas.Add(fruta);
            //redirecionar o usuario para a Index
            return RedirectToAction("Index");
        }


        public IActionResult Citricas()
        {
            return View();
        }
        public IActionResult Tropicais()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}
