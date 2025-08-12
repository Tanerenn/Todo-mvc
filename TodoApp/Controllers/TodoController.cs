using Microsoft.AspNetCore.Mvc;
using TodoApp.Services;

namespace TodoApp.Controllers
{
    public class TodoController : Controller
    {
        private static TodoService _service = new TodoService();

        public IActionResult Index()
        {
            var items = _service.GetAll();
            return View(items);
        }

        [HttpPost]
        public IActionResult Add(string title)
        {
            if(!string.IsNullOrWhiteSpace(title))
            {
                _service.Add(title);
            }
            return RedirectToAction("Index");
        }

        public IActionResult Done(int id)
        {
            _service.MarkDone(id);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            _service.Delete(id);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var item = _service.GetAll().FirstOrDefault(x=>x.Id ==id);
            if(item == null)
            {
                return NotFound();
            }
            return View(item);
        }

        [HttpPost]
        public IActionResult Edit(int id , string title)
        {
            if(string.IsNullOrWhiteSpace(title))
            {
                return BadRequest("Title cannot be empty");
            }
            var item = _service.GetAll().FirstOrDefault(x => x.Id == id);
            if(item == null)
            {
                return NotFound();
            }
            item.Title = title;
            return RedirectToAction("Index");
        }
    }
}
