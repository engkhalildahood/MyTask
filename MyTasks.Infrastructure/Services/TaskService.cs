using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using MyTasks.Application.DTOs;
using MyTasks.Application.Interfaces;
using MyTasks.Infrastructure.Data;

namespace MyTasks.Infrastructure.Services
{
    public class TaskService : ITaskService
    {
        private readonly AppDbContext _context;

        public TaskService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<TaskResponseDto>> GetAllAsync()
        {
            var tasks = await _context.Tasks.ToListAsync();

            return tasks.Select(task => MapToDto(task)).ToList();
        }
        public async Task<TaskResponseDto?> GetByIdAsync(int id)
        {
            var task = await _context.Tasks
                .FirstOrDefaultAsync(t => t.Id == id);
            if (task == null)
                return null;
            return MapToDto(task);
        }
        public async Task<TaskResponseDto> CreateAsync(CreateTaskDto dto)
        {
            var task = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow
            };
            await _context.Tasks.AddAsync(task);
            await _context.SaveChangesAsync();

            return MapToDto(task);
        }
        public async Task<TaskResponseDto?> UpdateAsync(int id, UpdateTaskDto dto)
        {
            var task = await _context.Tasks
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
                return null;

            task.Title = dto.Title;
            task.Description = dto.Description;
            task.IsCompleted = dto.IsCompleted;

            await _context.SaveChangesAsync();

            return MapToDto(task);
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var task = await _context.Tasks
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
                return false;

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<List<TaskResponseDto>> GetCompletedAsync()
        {
            var tasks = await _context.Tasks
                .Where(t => t.IsCompleted)
                .ToListAsync();

            return tasks.Select(task => MapToDto(task)).ToList();
        }
        public async Task<List<TaskResponseDto>> GetNotCompletedAsync()
        {
            var tasks = await _context.Tasks
                .Where(t => !t.IsCompleted)
                .ToListAsync();

            return tasks.Select(task => MapToDto(task)).ToList();
        }
        public async Task<List<TaskResponseDto>> SearchAsync(string title)
        {
            var tasks = await _context.Tasks
                .Where(t => t.Title.Contains(title))
                .ToListAsync();

            return tasks.Select(task => MapToDto(task)).ToList();
        }
        private static TaskResponseDto MapToDto(TaskItem task)
        {
            return new TaskResponseDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                IsCompleted = task.IsCompleted,
                CreatedAt = task.CreatedAt
            };
        }
    }
}