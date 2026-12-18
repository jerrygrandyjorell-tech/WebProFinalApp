using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using WebProFinalApp.Data;
using WebProFinalApp.Models;

namespace WebProFinalApp.Controllers;

public class AuthController : Controller
{
    private readonly AppDbContext _db;
    public AuthController(AppDbContext db) => _db = db;

    private static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }

    public IActionResult Register() => View();

    [HttpPost]
    public IActionResult Register(string fullName, string email, string password)
    {
        if (_db.Users.Any(u => u.Email == email))
        {
            ViewBag.Error = "Email is already registered.";
            return View();
        }

        var user = new User
        {
            FullName = fullName,
            Email = email,
            PasswordHash = HashPassword(password)
        };
        _db.Users.Add(user);
        _db.SaveChanges();

        HttpContext.Session.SetInt32("UserId", user.Id);
        HttpContext.Session.SetString("UserName", user.FullName);
        return RedirectToAction("Index", "Items");
    }

    public IActionResult Login() => View();

    [HttpPost]
    public IActionResult Login(string email, string password)
    {
        var hash = HashPassword(password);
        var user = _db.Users.FirstOrDefault(u => u.Email == email && u.PasswordHash == hash);
        if (user == null)
        {
            ViewBag.Error = "Invalid email or password.";
            return View();
        }

        HttpContext.Session.SetInt32("UserId", user.Id);
        HttpContext.Session.SetString("UserName", user.FullName);
        return RedirectToAction("Index", "Items");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}