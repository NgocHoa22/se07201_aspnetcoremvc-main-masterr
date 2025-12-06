using Xunit;
using Moq;
using SIMS.Controllers;
using SIMS.Interfaces;
using SIMS.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace SE07201.Tests
{
    public class StudentControllerTests
    {
        private StudentController CreateControllerWithUser(StudentService service, string role, string email)
        {
            var controller = new StudentController(service);
            var claims = new[]
            {
                new Claim(ClaimTypes.Role, role),
                new Claim(ClaimTypes.Email, email)
            };
            var identity = new ClaimsIdentity(claims, "TestAuthentication");
            var user = new ClaimsPrincipal(identity);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = user
                }
            };
            return controller;
        }

        [Fact]
        public async Task Details_ReturnsNotFound_WhenStudentNull()
        {
            // Arrange
            var serviceMock = new Mock<StudentService>();
            serviceMock.Setup(s => s.GetStudentByIdAsync(1)).ReturnsAsync((Student)null);
            var controller = new StudentController(serviceMock.Object);

            // Act
            var result = await controller.Details(1);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Details_HidesGPA_ForUserViewingOtherStudent()
        {
            // Arrange
            var student = new Student
            {
                StudentId = 5,
                Email = "other@gmail.com",
                GPA = 3.5m
            };
            var serviceMock = new Mock<StudentService>();
            serviceMock.Setup(s => s.GetStudentByIdAsync(5)).ReturnsAsync(student);
            var controller = CreateControllerWithUser(serviceMock.Object, "User", "me@gmail.com");

            // Act
            var result = await controller.Details(5);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.True((bool)controller.ViewBag.HideGPA);
            Assert.Equal(student, viewResult.Model);
        }

        [Fact]
        public async Task Details_ShowsGPA_ForUserViewingOwnProfile()
        {
            // Arrange
            var student = new Student
            {
                StudentId = 5,
                Email = "me@gmail.com",
                GPA = 3.5m
            };
            var serviceMock = new Mock<StudentService>();
            serviceMock.Setup(s => s.GetStudentByIdAsync(5)).ReturnsAsync(student);
            var controller = CreateControllerWithUser(serviceMock.Object, "User", "me@gmail.com");

            // Act
            var result = await controller.Details(5);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.False((bool)controller.ViewBag.HideGPA);
            Assert.Equal(student, viewResult.Model);
        }

        [Fact]
        public async Task Details_ShowsGPA_ForAdmin()
        {
            // Arrange
            var student = new Student
            {
                StudentId = 5,
                Email = "any@gmail.com",
                GPA = 4.0m
            };
            var serviceMock = new Mock<StudentService>();
            serviceMock.Setup(s => s.GetStudentByIdAsync(5)).ReturnsAsync(student);
            var controller = CreateControllerWithUser(serviceMock.Object, "Administrator", "admin@gmail.com");

            // Act
            var result = await controller.Details(5);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.False((bool)controller.ViewBag.HideGPA);
            Assert.Equal(student, viewResult.Model);
        }
    }
}
