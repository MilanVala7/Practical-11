using Practical_11.Models;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace Practical_11.Controllers
{
    public class PartialController : Controller
    {
        public static List<Person> persons = new List<Person>();

        // GET: Partial
        public ActionResult Index()
        {
            return View(persons);
        }

        // GET: Partial/Details/5
        public ActionResult Details(int id)
        {
            var person = persons.FirstOrDefault(x => x.Id == id);
            return View(person);
        }

        // GET: Partial/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Partial/Create
        [HttpPost]
        public ActionResult Create(Person p)
        {
            p.Id = persons.Count + 1;
            persons.Add(p);
            return RedirectToAction("Index");
        }

        // GET: Partial/Edit/5
        public ActionResult Edit(int id)
        {
            var person = persons.FirstOrDefault(x => x.Id == id);
            return View(person);
        }

        // POST: Partial/Edit/5
        [HttpPost]
        public ActionResult Edit(Person p)
        {
            var person = persons.FirstOrDefault(x => x.Id == p.Id);

            if (person == null)
            {
                return HttpNotFound();
            }

            person.Name = p.Name;
            person.Email = p.Email;
            person.DOB = p.DOB;
            person.Address = p.Address;

            return RedirectToAction("Index");
        }

        // GET: Partial/Delete/5
        public ActionResult Delete(int id)
        {
            Person person = persons.FirstOrDefault(x => x.Id == id);
            if (person == null)
            {
                return HttpNotFound();
            }
            return View(person);
        }

        // POST: Partial/Delete/5
        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            var person = persons.FirstOrDefault(x => x.Id == id);
            persons.Remove(person);
            return RedirectToAction("Index");
        }
    }
}