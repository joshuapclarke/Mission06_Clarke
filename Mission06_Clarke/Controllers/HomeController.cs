
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Required for .Include()
using Mission06_Clarke.Models;

namespace Mission06_Clarke.Controllers;

public class HomeController : Controller
{
    private readonly HiltonMoviesContext _context;

    public HomeController(HiltonMoviesContext context)
    {
        _context = context;
    }

    public IActionResult Index() => View();
    public IActionResult Joel() => View();

    [HttpGet]
    public IActionResult AddMovie()
    {
        // FIX: Populate the ViewBag so the dropdown doesn't crash
        ViewBag.Categories = _context.Categories.OrderBy(x => x.CategoryName).ToList();
        return View();
    }

    [HttpPost]
    public IActionResult AddMovie(Movie response)
    {
        if (ModelState.IsValid)
        {
            _context.HiltonMovies.Add(response);
            _context.SaveChanges();
            return View("Confirmation", response);
        }

        // FIX: Re-populate ViewBag if validation fails and we return to the form
        ViewBag.Categories = _context.Categories.OrderBy(x => x.CategoryName).ToList();
        return View(response);
    }

    [HttpGet]
    public IActionResult ListMovies()
    {
        // JOIN the tables to get CategoryName and handle the SQLite table mapping
        var movies = _context.HiltonMovies
            .Include(x => x.Category)
            .OrderBy(x => x.Title)
            .ToList();

        return View(movies);
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var movie = _context.HiltonMovies.Single(x => x.MovieId == id);
        ViewBag.Categories = _context.Categories.OrderBy(x => x.CategoryName).ToList();
        return View("AddMovie", movie);
    }

    [HttpPost]
    public IActionResult Edit(Movie updatedInfo)
    {
        if (ModelState.IsValid)
        {
            _context.Update(updatedInfo);
            _context.SaveChanges();
            return RedirectToAction("ListMovies");
        }

        ViewBag.Categories = _context.Categories.OrderBy(x => x.CategoryName).ToList();
        return View("AddMovie", updatedInfo);
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var recordToDelete = _context.HiltonMovies.Single(x => x.MovieId == id);
        return View(recordToDelete);
    }

    [HttpPost]
    public IActionResult Delete(Movie movieToDelete)
    {
        _context.HiltonMovies.Remove(movieToDelete);
        _context.SaveChanges();
        return RedirectToAction("ListMovies");
    }
}
