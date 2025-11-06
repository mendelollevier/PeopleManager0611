using Microsoft.AspNetCore.Mvc;
using PeopleManager.Ui.Mvc.Models;
using PeopleManager.Ui.Mvc.Repository;

namespace PeopleManager.Ui.Mvc.Controllers
{
    public class PeopleController(PeopleManagerDbContext dbContext) : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var people = dbContext.People.ToList();
            return View(people);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Person person)
        {
            dbContext.People.Add(person);
            dbContext.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var person = dbContext.People.FirstOrDefault(p => p.Id == id);

            return View(person);
        }

        [HttpPost]
        public IActionResult Edit(Person person)
        {
            //var dbPerson = dbContext.People.FirstOrDefault(p => p.Id == id);



            dbContext.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
