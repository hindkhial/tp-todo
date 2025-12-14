using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Todo.Services;

namespace Todo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthService authService;

        public AuthController(AuthService authService)
        {
            this.authService = authService;
        }

        [Route("/login")]
        public IActionResult Login()
        {
            return View();
        }


        [HttpPost]
        [Route("/login")]
        public IActionResult Login(LoginVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            authService.login(vm);

            return RedirectToActionPermanent("List","todo");

    }
}
