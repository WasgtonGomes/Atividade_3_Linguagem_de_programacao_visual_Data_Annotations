using Microsoft.AspNetCore.Mvc;
using Annotations.Models;
namespace Annotations.Controllers;

public class ClientePremiumViewModelController : Controller
{
    // GET: /ClientePremium/Cadastrar
    [HttpGet]
    public IActionResult Cadastrar()
    {
        return View();
    }

    // POST: /ClientePremium/Cadastrar
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Cadastrar(ClientePremiumViewModel cliente)
    {
        // ModelState.IsValid verifica se todas as regras de Data Annotations da Fintech foram atendidas
        if (!ModelState.IsValid)
        {
            // Se houver algum erro de validação (Ex: CPF ou Senha inválidos), retorna a mesma View com os dados e mensagens de erro
            return View(cliente);
        }

        // Se estiver tudo válido e nenhuma informação inválida passar, redireciona para a tela de sucesso
        return View("Sucesso", cliente);
    }
}