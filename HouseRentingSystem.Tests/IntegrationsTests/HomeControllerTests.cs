using HouseRentingSystem.Services.Houses;
using HouseRentingSystem.Web.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace HouseRentingSystem.Tests.IntegrationsTests
{
    public class HomeControllerTests
    {
        private HomeController homeController;

        [OneTimeSetUp]
        public void SetUp()
        {
             var mockService = new Mock<IHouseService>();
             this.homeController = new HomeController(mockService.Object);
        }

        [Test]
        public void Error_ShouldReturnCorrectView()
        {
            // Arrange: assign a valid status code to a variable
            var statusCode = 500;

            // Act: invoke the controller method with valid data
            var result = this.homeController.Error(statusCode);

            // Assert the returned result is not null
            Assert.IsNotNull(result);

            // Assert the returned result is a view
            var viewResult = result as ViewResult;
            Assert.IsNotNull(viewResult);
        }
    }
}
