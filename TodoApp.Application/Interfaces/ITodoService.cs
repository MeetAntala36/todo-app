using System;
using TodoApp.Application.DTOs;

namespace TodoApp.Application.Interfaces
{
    public interface ITodoService
    {
        Task<List<TodoDto>> GetAllTodosAsync();
        Task<TodoDto> GetTodoByIdAsync(int id);
        Task<TodoDto> CreateTodoAsync(CreateTodoDto createDto);
        Task<TodoDto> CompleteTodoAsync(int id);
        Task DeleteTodoAsync(int id);
    }
}