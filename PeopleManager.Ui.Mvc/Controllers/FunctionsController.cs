using Microsoft.AspNetCore.Mvc;
using PeopleManager.Ui.Mvc.Models;
using PeopleManager.Ui.Mvc.Repository;

namespace PeopleManager.Ui.Mvc.Controllers
{
    public class FunctionsController(PeopleManagerDbContext dbContext) : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var people = dbContext.Functions.ToList();
            return View(people);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Function function)
        {
            dbContext.Functions.Add(function);
            dbContext.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
