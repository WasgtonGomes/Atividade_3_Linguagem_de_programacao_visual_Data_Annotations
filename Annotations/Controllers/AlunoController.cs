using Microsoft.AspNetCore.Mvc;
using Annotations.Models;

namespace Annotations.Controllers;

public class AlunoController : Controller
{
    // GET: /Aluno/Cadastrar
    [HttpGet]
    public IActionResult Cadastrar()
    {
        return View();
    }

    // POST: /Aluno/Cadastrar
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Cadastrar(Aluno aluno)
    {
        // ModelState.IsValid verifica se todas as regras de Data Annotations foram atendidas
        if (!ModelState.IsValid)
        {
            // Se houver algum erro de validação, retorna a mesma View com os dados e mensagens de erro
            return View(aluno);
        }

        // Se estiver tudo válido, redireciona para a tela de sucesso
        return View("Sucesso", aluno);
    }
}
