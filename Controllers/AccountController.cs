using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesProductsWeb.Models;
using System.Security.Claims;


namespace SalesProductsWeb.Controllers
{
    public class AccountController : Controller
    {
        private readonly MyDbContext _context;

        private readonly PasswordHasher<Employee> _passwordHasher = new();

        public AccountController(MyDbContext context)
        {
            _context = context;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string login, string password)
        {
            var employee = await _context.Employees
                .Include(e => e.Role)
                .FirstOrDefaultAsync(e => e.Login == login);

            if (employee != null)
            {
                var result = _passwordHasher.VerifyHashedPassword(
                    employee,
                    employee.PasswordHash,
                    password);

                if (result == PasswordVerificationResult.Success)
                {

                    var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, employee.Login),
                    new Claim("EmployeeId", employee.EmployeeId.ToString()),
                    new Claim(ClaimTypes.Role, employee.Role.Name)
                };

                    var claimsIdentity = new ClaimsIdentity(
                        claims, CookieAuthenticationDefaults.AuthenticationScheme);

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity));

                    return RedirectToAction("Index", "Home");
                }
                /*else
                {
                    employee.PasswordHash = _passwordHasher.HashPassword(employee, password);
                    await _context.SaveChangesAsync();
                }*/
            }

            ViewBag.Error = "Неверный логин или пароль";
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }
    }
}
