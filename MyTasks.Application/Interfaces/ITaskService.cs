using MyTasks.Application.DTOs;
using System;

namespace MyTasks.Application.Interfaces
{
    public interface ITaskService
    {
        Task<List<TaskResponseDto>> GetAllAsync();
        Task<TaskResponseDto?> GetByIdAsync(int id);
        Task<TaskResponseDto> CreateAsync(CreateTaskDto dto);
        Task<TaskResponseDto?> UpdateAsync(int id, UpdateTaskDto dto);
        Task<bool> DeleteAsync(int id);
        Task<List<TaskResponseDto>> GetCompletedAsync();
        Task<List<TaskResponseDto>> GetNotCompletedAsync();
        Task<List<TaskResponseDto>> SearchAsync(string title);   
    }
}
