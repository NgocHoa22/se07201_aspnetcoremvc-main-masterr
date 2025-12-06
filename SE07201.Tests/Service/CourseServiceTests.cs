using FluentAssertions;
using Moq;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Services;
using Xunit;

namespace SIMS.Tests
{
    public class CourseServiceTests
    {
        #region Add Tests
        [Fact]
        public async Task AddCourseAsync_DuplicateCourseCode_ReturnsFalse()
        {
            // Arrange
            var mockRepo = new Mock<ICourseRepository>();
            mockRepo.Setup(r => r.CourseExistsAsync("INT101")).ReturnsAsync(true);
            var service = new CourseService(mockRepo.Object);
            var course = new Course { CourseCode = "INT101", CourseName = "C#" };

            // Act
            var result = await service.AddCourseAsync(course);

            // Assert
            result.Should().BeFalse();
            mockRepo.Verify(r => r.AddCourseAsync(It.IsAny<Course>()), Times.Never);
        }

        [Fact]
        public async Task AddCourseAsync_ValidCourse_CallsRepositoryAndReturnsTrue()
        {
            // Arrange
            var mockRepo = new Mock<ICourseRepository>();
            mockRepo.Setup(r => r.CourseExistsAsync("MAT101")).ReturnsAsync(false);
            mockRepo.Setup(r => r.AddCourseAsync(It.IsAny<Course>())).ReturnsAsync(true);
            var service = new CourseService(mockRepo.Object);
            var course = new Course { CourseCode = "MAT101", CourseName = "Toán cao cấp" };

            // Act
            var result = await service.AddCourseAsync(course);

            // Assert
            result.Should().BeTrue();
            mockRepo.Verify(r => r.AddCourseAsync(course), Times.Once);
        }
        #endregion
        [Fact]
        public async Task UpdateCourseAsync_ValidCourse_CallsRepositoryAndReturnsTrue()
        {
            // Arrange
            var mockRepo = new Mock<ICourseRepository>();
            var existingCourse = new Course { CourseId = 1, CourseCode = "INT101", CourseName = "C#" };
            mockRepo.Setup(r => r.GetCourseByIdAsync(1)).ReturnsAsync(existingCourse);
            mockRepo.Setup(r => r.CourseExistsAsync("INT102")).ReturnsAsync(false);
            mockRepo.Setup(r => r.UpdateCourseAsync(It.IsAny<Course>())).ReturnsAsync(true);

            var service = new CourseService(mockRepo.Object);
            var updatedCourse = new Course { CourseId = 1, CourseCode = "INT102", CourseName = "C# Advanced" };

            // Act
            var result = await service.UpdateCourseAsync(updatedCourse);

            // Assert
            result.Should().BeTrue();
            mockRepo.Verify(r => r.UpdateCourseAsync(updatedCourse), Times.Once);
        }

        [Fact]
        public async Task UpdateCourseAsync_SameCourseCode_CallsRepositoryAndReturnsTrue()
        {
            // Arrange
            var mockRepo = new Mock<ICourseRepository>();
            var existingCourse = new Course { CourseId = 1, CourseCode = "INT101", CourseName = "C#" };
            mockRepo.Setup(r => r.GetCourseByIdAsync(1)).ReturnsAsync(existingCourse);
            mockRepo.Setup(r => r.UpdateCourseAsync(It.IsAny<Course>())).ReturnsAsync(true);

            var service = new CourseService(mockRepo.Object);
            var updatedCourse = new Course { CourseId = 1, CourseCode = "INT101", CourseName = "C# Updated" };

            // Act
            var result = await service.UpdateCourseAsync(updatedCourse);

            // Assert
            result.Should().BeTrue();
            mockRepo.Verify(r => r.UpdateCourseAsync(updatedCourse), Times.Once);
            mockRepo.Verify(r => r.CourseExistsAsync(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task DeleteCourseAsync_ExistingCourse_CallsRepositoryAndReturnsTrue()
        {
            // Arrange
            var mockRepo = new Mock<ICourseRepository>();
            var existingCourse = new Course { CourseId = 1, CourseCode = "INT101", CourseName = "C#" };
            mockRepo.Setup(r => r.GetCourseByIdAsync(1)).ReturnsAsync(existingCourse);
            mockRepo.Setup(r => r.DeleteCourseAsync(1)).ReturnsAsync(true);

            var service = new CourseService(mockRepo.Object);

            // Act
            var result = await service.DeleteCourseAsync(1);

            // Assert
            result.Should().BeTrue();
            mockRepo.Verify(r => r.DeleteCourseAsync(1), Times.Once);
        }

        [Fact]
        public async Task DeleteCourseAsync_RepositoryReturnsFalse_ReturnsFalse()
        {
            // Arrange
            var mockRepo = new Mock<ICourseRepository>();
            var existingCourse = new Course { CourseId = 1, CourseCode = "INT101", CourseName = "C#" };
            mockRepo.Setup(r => r.GetCourseByIdAsync(1)).ReturnsAsync(existingCourse);
            mockRepo.Setup(r => r.DeleteCourseAsync(1)).ReturnsAsync(false);

            var service = new CourseService(mockRepo.Object);

            // Act
            var result = await service.DeleteCourseAsync(1);

            // Assert
            result.Should().BeFalse();
            mockRepo.Verify(r => r.DeleteCourseAsync(1), Times.Once);
        }
    }
}