using System;
using Microsoft.AspNetCore.Mvc;
using TodoApp.Application.DTOs;
using TodoApp.Application.Interfaces;
using TodoApp.Domain.Exceptions;

namespace TodoApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodosController : ControllerBase
    {
        private readonly ITodoService _todoService;

        public TodosController(ITodoService todoService)
        {
            _todoService = todoService;
        }

        // GET: api/todos
        [HttpGet]
        public async Task<ActionResult<List<TodoDto>>> GetAll()
        {
            var todos = await _todoService.GetAllTodosAsync();
            return Ok(todos);
        }

        // GET: api/todos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TodoDto>> GetById(int id)
        {
            try
            {
                var todo = await _todoService.GetTodoByIdAsync(id);
                return Ok(todo);
            }
            catch (TodoNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // POST: api/todos
        [HttpPost]
        public async Task<ActionResult<TodoDto>> Create([FromBody] CreateTodoDto createDto)
        {
            var todo = await _todoService.CreateTodoAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = todo.Id }, todo);
        }

        // PUT: api/todos/5/complete
        [HttpPut("{id}/complete")]
        public async Task<ActionResult<TodoDto>> Complete(int id)
        {
            try
            {
                var todo = await _todoService.CompleteTodoAsync(id);
                return Ok(todo);
            }
            catch (TodoNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // DELETE: api/todos/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                await _todoService.DeleteTodoAsync(id);
                return NoContent();
            }
            catch (TodoNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
