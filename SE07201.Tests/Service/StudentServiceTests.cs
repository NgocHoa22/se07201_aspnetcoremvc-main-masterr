using FluentAssertions;
using Moq;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Services;
using Xunit;
using System.Threading.Tasks;

namespace SE07201.Tests
{
    public class StudentServiceTests
    {
        #region Add Tests
        [Fact]
        public async Task AddStudentAsync_DuplicateStudentCode_ReturnsFalse()
        {
            // Arrange
            var mockRepo = new Mock<IStudentRepository>();
            mockRepo.Setup(r => r.StudentExistsAsync("SE123456")).ReturnsAsync(true);
            var service = new StudentService(mockRepo.Object);
            var student = new Student { StudentCode = "SE123456", FullName = "Nguyen Van A" };

            // Act
            var result = await service.AddStudentAsync(student);

            // Assert
            result.Should().BeFalse();
            mockRepo.Verify(r => r.AddStudentAsync(It.IsAny<Student>()), Times.Never);
        }

        [Fact]
        public async Task AddStudentAsync_ValidStudent_CallsRepositoryAndReturnsTrue()
        {
            // Arrange
            var mockRepo = new Mock<IStudentRepository>();
            mockRepo.Setup(r => r.StudentExistsAsync("SE789012")).ReturnsAsync(false);
            mockRepo.Setup(r => r.AddStudentAsync(It.IsAny<Student>())).ReturnsAsync(true);
            var service = new StudentService(mockRepo.Object);
            var student = new Student { StudentCode = "SE789012", FullName = "Tran Thi B" };

            // Act
            var result = await service.AddStudentAsync(student);

            // Assert
            result.Should().BeTrue();
            mockRepo.Verify(r => r.AddStudentAsync(student), Times.Once);
        }
        #endregion

        #region Update Tests
        [Fact]
        public async Task UpdateStudentAsync_StudentNotExists_ReturnsFalse()
        {
            // Arrange
            var mockRepo = new Mock<IStudentRepository>();
            mockRepo.Setup(r => r.GetStudentByIdAsync(1)).ReturnsAsync((Student)null);
            var service = new StudentService(mockRepo.Object);
            var student = new Student { StudentId = 1, StudentCode = "SE123456" };

            // Act
            var result = await service.UpdateStudentAsync(student);

            // Assert
            result.Should().BeFalse();
            mockRepo.Verify(r => r.UpdateStudentAsync(It.IsAny<Student>()), Times.Never);
        }

        [Fact]
        public async Task UpdateStudentAsync_DuplicateStudentCode_ReturnsFalse()
        {
            // Arrange
            var mockRepo = new Mock<IStudentRepository>();
            var existingStudent = new Student { StudentId = 1, StudentCode = "SE123456" };
            mockRepo.Setup(r => r.GetStudentByIdAsync(1)).ReturnsAsync(existingStudent);
            mockRepo.Setup(r => r.StudentExistsAsync("SE789012")).ReturnsAsync(true);

            var service = new StudentService(mockRepo.Object);
            var updatedStudent = new Student { StudentId = 1, StudentCode = "SE789012" };

            // Act
            var result = await service.UpdateStudentAsync(updatedStudent);

            // Assert
            result.Should().BeFalse();
            mockRepo.Verify(r => r.UpdateStudentAsync(It.IsAny<Student>()), Times.Never);
        }

        [Fact]
        public async Task UpdateStudentAsync_ValidStudent_CallsRepositoryAndReturnsTrue()
        {
            // Arrange
            var mockRepo = new Mock<IStudentRepository>();
            var existingStudent = new Student { StudentId = 1, StudentCode = "SE123456" };
            mockRepo.Setup(r => r.GetStudentByIdAsync(1)).ReturnsAsync(existingStudent);
            mockRepo.Setup(r => r.StudentExistsAsync("SE999999")).ReturnsAsync(false);
            mockRepo.Setup(r => r.UpdateStudentAsync(It.IsAny<Student>())).ReturnsAsync(true);

            var service = new StudentService(mockRepo.Object);
            var updatedStudent = new Student { StudentId = 1, StudentCode = "SE999999" };

            // Act
            var result = await service.UpdateStudentAsync(updatedStudent);

            // Assert
            result.Should().BeTrue();
            mockRepo.Verify(r => r.UpdateStudentAsync(updatedStudent), Times.Once);
        }
        #endregion

        #region Delete Tests
        [Fact]
        public async Task DeleteStudentAsync_StudentNotExists_ReturnsFalse()
        {
            // Arrange
            var mockRepo = new Mock<IStudentRepository>();
            mockRepo.Setup(r => r.GetStudentByIdAsync(999)).ReturnsAsync((Student)null);
            var service = new StudentService(mockRepo.Object);

            // Act
            var result = await service.DeleteStudentAsync(999);

            // Assert
            result.Should().BeFalse();
            mockRepo.Verify(r => r.DeleteStudentAsync(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task DeleteStudentAsync_ExistingStudent_CallsRepositoryAndReturnsTrue()
        {
            // Arrange
            var mockRepo = new Mock<IStudentRepository>();
            var existingStudent = new Student { StudentId = 1, StudentCode = "SE123456" };
            mockRepo.Setup(r => r.GetStudentByIdAsync(1)).ReturnsAsync(existingStudent);
            mockRepo.Setup(r => r.DeleteStudentAsync(1)).ReturnsAsync(true);

            var service = new StudentService(mockRepo.Object);

            // Act
            var result = await service.DeleteStudentAsync(1);

            // Assert
            result.Should().BeTrue();
            mockRepo.Verify(r => r.DeleteStudentAsync(1), Times.Once);
        }
        #endregion
    }
}