using CandidatosBusiness;
using CandidatosUI.Models;
using Microsoft.AspNetCore.Mvc;

namespace CandidatosUI.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUsuarioService _usuarioService;

        public AccountController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel vm, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
                return View(vm);

            // Busca no banco
            var user = await _usuarioService.ValidarLoginAsync(vm.Username, vm.Password);
            if (user == null)
            {
                ModelState.AddModelError("", "Usuário ou senha inválidos.");
                return View(vm);
            }

            // Se validou, redireciona para a Home
            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }
    }
}
