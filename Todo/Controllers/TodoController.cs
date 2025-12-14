using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Todo.Mappers;
using Todo.Models;
using Todo.Services;
using Todo.ViewModels;


namespace Todo.Controllers
{
    public class TodoController : Controller
    {
        ISessionManagerService session;
        public TodoController(ISessionManagerService session)
        {
            this.session = session;
        }
        // GET: TodoController
        public IActionResult Index()
        {
            List<Todos> list = session.Get<List<Todos>>("todos", HttpContext);
            return View();
        }
                public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
                public IActionResult Add(TodoAddVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            List<Todos> list;
            if(HttpContext.Session.GetString("todos") == null)
            {
                list = new List<Todos>();
            }
            else
            {
                list = session.Get<List<Todos>>("todos", HttpContext);
            }
            
            TodoMapper mapper = new TodoMapper();
            Todos todo= mapper.GetTodoFromTodoAddVM(vm);
    
            list.Add(todo);
            
            session.Add("todos", list,  HttpContext);
            return RedirectToAction("Index");
        }

    }
}
