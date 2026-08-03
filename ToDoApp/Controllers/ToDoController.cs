using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ToDoApp.Data;
using ToDoApp.Models;

namespace ToDoApp.Controllers {
    public class ToDoController : Controller {

        private readonly ApplicationDbContext _context;

        public ToDoController(ApplicationDbContext context) {
            _context = context;
        }

        public async Task<IActionResult> Index() {

            var todos = await _context.ToDos.ToListAsync();

            return View(todos);
        }


        [HttpGet]
        public IActionResult Create() {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(ToDo todo) {
            if (!ModelState.IsValid) {
                return View(todo);
            }

            _context.ToDos.Add(todo);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id) {
            var todo = await _context.ToDos.FirstOrDefaultAsync(x => x.Id == id);

            if (todo == null) {
                return NotFound();
            }

            return View(todo);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ToDo todo) {

            if(!ModelState.IsValid) {
                return View(todo);
            }
            _context.ToDos.Update(todo);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id) {
            var todo = await _context.ToDos.FirstOrDefaultAsync(x => x.Id == id);
            if (todo == null) {
                return NotFound();
            }
            _context.ToDos.Remove(todo);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
