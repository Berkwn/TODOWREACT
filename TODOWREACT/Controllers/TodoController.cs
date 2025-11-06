using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TODOWREACT.Context;
using TODOWREACT.Dto;

namespace TODOWREACT.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TodoController(AppDbContext context)
        {
            _context = context;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetTodos()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return Unauthorized("Kullanıcıya ait data yok ");
            }
            int userId = int.Parse(userIdClaim.Value);

            var todos = await _context.Todos.Where(x => x.UserId == userId).ToListAsync();

            return Ok(todos);

            
        }
        [Authorize]

        [HttpPost]
        public async Task<IActionResult> GetTodoById(int Id)
        {
            var res =await _context.Todos.FirstOrDefaultAsync(x => x.Id == Id);
            if (Id == 0) return NotFound();
            return Ok(res);
        }
        [Authorize]
        [HttpDelete("{id}")]   
        public async Task<IActionResult> DeleteTodo(int id)
        {
            var todo =await _context.Todos.FindAsync(id);
            if(todo == null)
            {
                return NotFound("Id Not Found");
            }

            _context.Todos.Remove(todo);
            await _context.SaveChangesAsync();
            return Ok(todo);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateTodo(TodoDto todoDto)
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return Unauthorized("Kullanıcı kimliği bulunamadı");
            }

            int userId = int.Parse(userIdClaim.Value);
            var todo = new Models.Todo()
            {
                UserId=userId,
               Title=todoDto.title,
             
               isCompleted=todoDto.isCompleted,
            };

            _context.Todos.Add(todo);
            await _context.SaveChangesAsync();
            return Ok(todo);
        }
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTodo(int id,[FromBody] TodoDto todoDto)
        {
            var existingTodo = await _context.Todos.FindAsync(id);
            if (existingTodo == null) 
            {
                return NotFound("todo not found");
            }

            existingTodo.Title = todoDto.title;
            existingTodo.isCompleted = todoDto.isCompleted;
            

            _context.Todos.Update(existingTodo);
            await _context.SaveChangesAsync();
            return Ok(existingTodo);
        }
    }
}
