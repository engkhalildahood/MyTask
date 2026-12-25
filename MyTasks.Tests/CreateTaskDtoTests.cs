using System.ComponentModel.DataAnnotations;
using MyTasks.Application.DTOs;

namespace MyTasks.Tests
{
    public class CreateTaskDtoTests
    {
        private static bool IsValid(CreateTaskDto dto)
        {
            return Validator.TryValidateObject(
                dto, new ValidationContext(dto), new List<ValidationResult>(), validateAllProperties: true);
        }

        [Theory]
        [InlineData(1, true)]
        [InlineData(100, true)]
        [InlineData(101, false)]
        public void Title_MustNotExceed100Characters(int length, bool expected)
        {
            var dto = new CreateTaskDto { Title = new string('a', length), Description = "Description" };

            Assert.Equal(expected, IsValid(dto));
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Title_IsRequired(string title)
        {
            var dto = new CreateTaskDto { Title = title, Description = "Description" };

            Assert.False(IsValid(dto));
        }

        [Theory]
        [InlineData(500, true)]
        [InlineData(501, false)]
        public void Description_MustNotExceed500Characters(int length, bool expected)
        {
            var dto = new CreateTaskDto { Title = "Title", Description = new string('a', length) };

            Assert.Equal(expected, IsValid(dto));
        }
    }
}
