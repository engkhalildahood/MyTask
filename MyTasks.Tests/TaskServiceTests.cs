using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using MyTasks.Application.DTOs;
using MyTasks.Infrastructure.Data;
using MyTasks.Infrastructure.Services;

namespace MyTasks.Tests
{
    public class TaskServiceTests
    {
        // Every test gets its own empty database, so tests cannot affect each other.
        private static AppDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        private static TaskItem NewTask(string title, bool isCompleted = false)
        {
            return new TaskItem
            {
                Title = title,
                Description = "Test description",
                IsCompleted = isCompleted,
                CreatedAt = DateTime.UtcNow
            };
        }

        private static async Task<int> SeedAsync(AppDbContext context, params TaskItem[] tasks)
        {
            context.Tasks.AddRange(tasks);
            await context.SaveChangesAsync();
            return tasks[0].Id;
        }

        [Fact]
        public async Task CreateAsync_SavesTask_AsNotCompleted()
        {
            using var context = CreateContext();
            var service = new TaskService(context);

            var result = await service.CreateAsync(new CreateTaskDto
            {
                Title = "Learn EF Core",
                Description = "Read about migrations"
            });

            var saved = await context.Tasks.SingleAsync();
            Assert.Equal(saved.Id, result.Id);
            Assert.Equal("Learn EF Core", saved.Title);
            Assert.False(saved.IsCompleted);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsEmptyList_WhenThereAreNoTasks()
        {
            using var context = CreateContext();

            var result = await new TaskService(context).GetAllAsync();

            Assert.Empty(result);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsTask_WhenItExists()
        {
            using var context = CreateContext();
            var id = await SeedAsync(context, NewTask("Write tests"));

            var result = await new TaskService(context).GetByIdAsync(id);

            Assert.NotNull(result);
            Assert.Equal("Write tests", result.Title);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsNull_WhenTaskDoesNotExist()
        {
            using var context = CreateContext();

            var result = await new TaskService(context).GetByIdAsync(999);

            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateAsync_ChangesAllEditableFields()
        {
            using var context = CreateContext();
            var id = await SeedAsync(context, NewTask("Old title"));

            await new TaskService(context).UpdateAsync(id, new UpdateTaskDto
            {
                Title = "New title",
                Description = "New description",
                IsCompleted = true
            });

            var saved = await context.Tasks.SingleAsync();
            Assert.Equal("New title", saved.Title);
            Assert.Equal("New description", saved.Description);
            Assert.True(saved.IsCompleted);
        }

        [Fact]
        public async Task UpdateAsync_ReturnsNull_WhenTaskDoesNotExist()
        {
            using var context = CreateContext();

            var result = await new TaskService(context).UpdateAsync(999, new UpdateTaskDto
            {
                Title = "Title",
                Description = "Description"
            });

            Assert.Null(result);
        }

        [Fact]
        public async Task DeleteAsync_RemovesTask_AndReturnsTrue()
        {
            using var context = CreateContext();
            var id = await SeedAsync(context, NewTask("Delete me"));

            var deleted = await new TaskService(context).DeleteAsync(id);

            Assert.True(deleted);
            Assert.Empty(context.Tasks);
        }

        [Fact]
        public async Task DeleteAsync_ReturnsFalse_WhenTaskDoesNotExist()
        {
            using var context = CreateContext();

            Assert.False(await new TaskService(context).DeleteAsync(999));
        }

        [Fact]
        public async Task CompletedFilters_SplitTasksCorrectly()
        {
            using var context = CreateContext();
            await SeedAsync(context, NewTask("Done", isCompleted: true), NewTask("Pending"));
            var service = new TaskService(context);

            var completed = await service.GetCompletedAsync();
            var pending = await service.GetNotCompletedAsync();

            Assert.Equal("Done", Assert.Single(completed).Title);
            Assert.Equal("Pending", Assert.Single(pending).Title);
        }

        [Fact]
        public async Task SearchAsync_ReturnsOnlyMatchingTitles()
        {
            using var context = CreateContext();
            await SeedAsync(context, NewTask("Learn C#"), NewTask("Learn SQL"), NewTask("Buy milk"));

            var result = await new TaskService(context).SearchAsync("Learn");

            Assert.Equal(2, result.Count);
            Assert.DoesNotContain(result, t => t.Title == "Buy milk");
        }
    }
}
