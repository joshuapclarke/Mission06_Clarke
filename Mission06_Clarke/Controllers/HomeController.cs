using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Mission06_Clarke.Models;

namespace Mission06_Clarke.Controllers;

public class HomeController : Controller
{ 
    private readonly HiltonMoviesContext _context; 
    
    public HomeController(HiltonMoviesContext context) 
    {
        _context = context;
    }

    public IActionResult Index() 
    { 
        return View(); 
    }

    public IActionResult Privacy() 
    { 
        return View();
    }

    // The "Get to Know Joel" page
    public IActionResult Joel()
    { 
        return View();
    }

    [HttpGet]
    public IActionResult AddMovie()
    {
        return View();
    }
    
    [HttpPost] 
    public IActionResult AddMovie(Movie response)
    { 
        // Validate the form data
        if (ModelState.IsValid) 
        { 
            _context.HiltonMovies.Add(response); 
            _context.SaveChanges();
            // Redirect to a confirmation page or back to the form
            return View("Confirmation", response); 
        }
            
        // If invalid, return the form with errors
        return View(response);
    }
}