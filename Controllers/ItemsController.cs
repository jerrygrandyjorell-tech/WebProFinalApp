using Microsoft.AspNetCore.Mvc;
using WebProFinalApp.Data;
using WebProFinalApp.Models;

namespace WebProFinalApp.Controllers;

public class ItemsController : Controller
{
    private readonly AppDbContext _db;
    public ItemsController(AppDbContext db) => _db = db;

    private int? CurrentUserId => HttpContext.Session.GetInt32("UserId");

    // READ
    public IActionResult Index()
    {
        if (CurrentUserId == null) return RedirectToAction("Login", "Auth");
        var items = _db.Items.Where(i => i.UserId == CurrentUserId).ToList();
        return View(items);
    }

    // CREATE
    public IActionResult Create()
    {
        if (CurrentUserId == null) return RedirectToAction("Login", "Auth");
        return View();
    }

    [HttpPost]
    public IActionResult Create(Item item)
    {
        if (CurrentUserId == null) return RedirectToAction("Login", "Auth");
        item.UserId = CurrentUserId.Value;
        item.CreatedAt = DateTime.Now;
        _db.Items.Add(item);
        _db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    // UPDATE
    public IActionResult Edit(int id)
    {
        if (CurrentUserId == null) return RedirectToAction("Login", "Auth");
        var item = _db.Items.FirstOrDefault(i => i.Id == id && i.UserId == CurrentUserId);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost]
    public IActionResult Edit(Item item)
    {
        if (CurrentUserId == null) return RedirectToAction("Login", "Auth");
        var existing = _db.Items.FirstOrDefault(i => i.Id == item.Id && i.UserId == CurrentUserId);
        if (existing == null) return NotFound();

        existing.Title = item.Title;
        existing.Category = item.Category;
        existing.Description = item.Description;
        _db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    // DELETE
    [HttpPost]
    public IActionResult Delete(int id)
    {
        if (CurrentUserId == null) return RedirectToAction("Login", "Auth");
        var item = _db.Items.FirstOrDefault(i => i.Id == id && i.UserId == CurrentUserId);
        if (item != null)
        {
            _db.Items.Remove(item);
            _db.SaveChanges();
        }
        return RedirectToAction(nameof(Index));
    }
}