using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using VendingWeb.Services;
using VendingWeb.Models;

namespace VendingWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApiService _apiService;

        public HomeController(ApiService apiService)
        {
            _apiService = apiService;
        }

        // Главная страница
        public IActionResult Index()
        {
            // Проверяем, авторизован ли пользователь
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Token")))
            {
                return RedirectToAction("Login");
            }
            return View();
        }

        // Страница входа
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            try
            {
                var response = await _apiService.PostAsync<LoginViewModel, LoginResponse>("auth/login", model);
                HttpContext.Session.SetString("Token", response.Token);
                HttpContext.Session.SetString("FullName", response.FullName);
                HttpContext.Session.SetString("RoleId", response.RoleId.ToString());
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Неверный email или пароль";
                return View();
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        public IActionResult Machines()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Token")))
                return RedirectToAction("Login");
            return View();
        }

        public IActionResult Calendar()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Token")))
                return RedirectToAction("Login");
            return View();
        }

        public IActionResult Schedule()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Token")))
                return RedirectToAction("Login");
            return View();
        }
    }
}