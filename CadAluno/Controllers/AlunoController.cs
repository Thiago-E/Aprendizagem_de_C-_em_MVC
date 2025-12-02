using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using CadAluno.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace CadAluno.Controllers
{
   
    public class AlunoController : Controller
    {
        private readonly ILogger<AlunoController> _logger;

        public AlunoController(ILogger<AlunoController> logger)
        {
            _logger = logger;
        }

        private static List<Aluno> Alunos = new  List<Aluno>
        {
            new Aluno{ID = 1,Nome = "Thiago Moura", idade = 17},
            new Aluno{ID = 2,Nome = "Murilo Crevelaro", idade = 17},
            new Aluno{ID = 3,Nome = "Felipe Gonçalves", idade = 17},
            new Aluno{ID = 4,Nome = "James Ribeiro", idade = 16},
            new Aluno{ID = 5,Nome = "Lucas Marinheiro", idade = 16}
        };

        public IActionResult Index()
        {
            return View(Alunos);
        }
        public IActionResult Create(Aluno aluno)
        {
            aluno.ID = Alunos.Max(aluno => aluno.ID) + 1;
            Alunos.Add(aluno);
            return RedirectToAction(nameof (Index));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}