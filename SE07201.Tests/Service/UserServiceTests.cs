using Moq;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Services;
using SIMS.SimsDbContext.Entities;
using System.Threading.Tasks;
using Xunit;

namespace SIMS.Tests
{
    public class UserServiceTests
    {
        [Fact]
        public async Task LoginUser_OldPlainTextPassword_AutoRehashAndLoginSuccess()
        {
            // Arrange
            var mockRepo = new Mock<IUserRepository>();
            var oldUser = new Users
            {
                Id = 1,
                Username = "admin",
                Password = "123456"  // mật khẩu cũ chưa hash
            };

            mockRepo.Setup(r => r.GetUserByUsernameAsync("admin")).ReturnsAsync(oldUser);
            mockRepo.Setup(r => r.UpdateUserAsync(It.IsAny<Users>())).ReturnsAsync(true);

            var service = new UserService(mockRepo.Object);

            // Act
            var result = await service.LoginUser("admin", "123456");

            // Assert
            Assert.NotNull(result);
            Assert.StartsWith("$2a$", result.Password); // phải đã được hash lại
            mockRepo.Verify(r => r.UpdateUserAsync(It.Is<Users>(u => u.Password.StartsWith("$2a$"))), Times.Once);
        }
    }
}