using System;
using TodoApp.Application.DTOs;
using TodoApp.Application.Interfaces;
using TodoApp.Domain.Entities;
using TodoApp.Domain.Exceptions;

namespace TodoApp.Application.Services
{
    public class TodoService : ITodoService
    {
        private readonly ITodoRepository _repository;

        public TodoService(ITodoRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<TodoDto>> GetAllTodosAsync()
        {
            var todos = await _repository.GetAllAsync();
            
            return todos.Select(t => new TodoDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                IsCompleted = t.IsCompleted,
                CreatedAt = t.CreatedAt,
                CompletedAt = t.CompletedAt
            }).ToList();
        }

        public async Task<TodoDto> GetTodoByIdAsync(int id)
        {
            var todo = await _repository.GetByIdAsync(id);
            
            if (todo == null)
                throw new TodoNotFoundException(id);

            return new TodoDto
            {
                Id = todo.Id,
                Title = todo.Title,
                Description = todo.Description,
                IsCompleted = todo.IsCompleted,
                CreatedAt = todo.CreatedAt,
                CompletedAt = todo.CompletedAt
            };
        }

        public async Task<TodoDto> CreateTodoAsync(CreateTodoDto createDto)
        {
            var todo = new Todo
            {
                Title = createDto.Title,
                Description = createDto.Description,
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow
            };

            var created = await _repository.AddAsync(todo);

            return new TodoDto
            {
                Id = created.Id,
                Title = created.Title,
                Description = created.Description,
                IsCompleted = created.IsCompleted,
                CreatedAt = created.CreatedAt
            };
        }

        public async Task<TodoDto> CompleteTodoAsync(int id)
        {
            var todo = await _repository.GetByIdAsync(id);
            
            if (todo == null)
                throw new TodoNotFoundException(id);

            // Domain logic
            todo.MarkAsCompleted();
            
            await _repository.UpdateAsync(todo);

            return new TodoDto
            {
                Id = todo.Id,
                Title = todo.Title,
                Description = todo.Description,
                IsCompleted = todo.IsCompleted,
                CreatedAt = todo.CreatedAt,
                CompletedAt = todo.CompletedAt
            };
        }

        public async Task DeleteTodoAsync(int id)
        {
            var todo = await _repository.GetByIdAsync(id);
            
            if (todo == null)
                throw new TodoNotFoundException(id);

            await _repository.DeleteAsync(id);
        }
    }
}