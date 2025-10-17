using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Todos.Data;
using Todos.Models;


namespace Todos.Controllers
{
    public class TodosController : Controller
    {
        private readonly AppDbContext _context;
        public TodosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Todos
        public async Task<IActionResult> Index()
        {
            var items = await _context.Todos.OrderBy(t => t.DueDate).ToListAsync();

            return View(items);
        }

        // GET: /Todos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var todo = await _context.Todos.FirstOrDefaultAsync(t => t.Id == id);
            if (todo == null) return NotFound();
            return View(todo);
        }

        // GET: /Todos/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Todos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Notes,AssignedTo,IsCompleted,DueDate")] Todo todo)
        {
            if (!ModelState.IsValid) return View(todo);
            _context.Todos.Add(todo);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Todos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var todo = await _context.Todos.FindAsync(id);
            if (todo == null) return NotFound();
            return View(todo);
        }

        // POST: /Todos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Notes,AssignedTo,IsCompleted,DueDate")] Todo todo)
        {
            if (id != todo.Id) return NotFound();
            if (!ModelState.IsValid) return View(todo);

            try
            {
                _context.Update(todo);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Todos.AnyAsync(e => e.Id == id)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: /Todos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var todo = await _context.Todos.FirstOrDefaultAsync(t => t.Id == id);
            if (todo == null) return NotFound();
            return View(todo);
        }

        // POST: /Todos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var todo = await _context.Todos.FindAsync(id);
            if (todo != null)
            {
                _context.Todos.Remove(todo);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // API Endpoints for Single Page CRUD
        [HttpGet]
        public async Task<IActionResult> GetTodos()
        {
            var todos = await _context.Todos.OrderBy(t => t.DueDate).ToListAsync();
            return Json(todos);
        }

        [HttpPost]
        public async Task<IActionResult> AddOrEdit([FromBody] Todo todo)
        {
            try
            {
                if (todo.Id == 0)
                {
                    // Create new todo
                    _context.Todos.Add(todo);
                    await _context.SaveChangesAsync();
                    return Json(new { success = true, message = "Todo created successfully!" });
                }
                else
                {
                    // Update existing todo
                    var existingTodo = await _context.Todos.FindAsync(todo.Id);
                    if (existingTodo == null)
                    {
                        return Json(new { success = false, message = "Todo not found!" });
                    }

                    existingTodo.Notes = todo.Notes;
                    existingTodo.AssignedTo = todo.AssignedTo;
                    existingTodo.DueDate = todo.DueDate;
                    existingTodo.IsCompleted = todo.IsCompleted;

                    await _context.SaveChangesAsync();
                    return Json(new { success = true, message = "Todo updated successfully!" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Operation failed: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteApi([FromBody] int id)
        {
            try
            {
                var todo = await _context.Todos.FindAsync(id);
                if (todo != null)
                {
                    _context.Todos.Remove(todo);
                    await _context.SaveChangesAsync();
                    return Json(new { success = true, message = "Todo deleted successfully!" });
                }
                return Json(new { success = false, message = "Todo not found!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Delete failed: " + ex.Message });
            }
        }
    }


}