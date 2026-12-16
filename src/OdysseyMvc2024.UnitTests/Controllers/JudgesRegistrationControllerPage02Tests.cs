using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Routing;
using Moq;
using OdysseyMvc2024.Controllers;
using OdysseyMvc2024.Models;
using OdysseyMvc2024.ViewData.JudgesRegistration;

namespace OdysseyMvc2024.UnitTests.Controllers;

public sealed class JudgesRegistrationControllerPage02Tests
{
    [Fact]
    public void JudgeEntity_WillingToBeScorechecker_AllowsAllRadioButtonValues()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<OdysseyEntities>()
            .UseSqlServer("Server=(local);Database=OdysseyRegistration;Integrated Security=True;TrustServerCertificate=True;")
            .Options;
        using var context = new OdysseyEntities(options);

        // Act
        var maxLength = context.Model
            .FindEntityType(typeof(Judge))!
            .FindProperty(nameof(Judge.WillingToBeScorechecker))!
            .GetMaxLength();

        // Assert
        maxLength.Should().Be(100);
        maxLength.Should().BeGreaterThanOrEqualTo("I only want to be a score checker (preference honored when possible).".Length);
    }

    [Theory]
    [InlineData("I only want to be a score checker (preference honored when possible).")]
    [InlineData("I am willing to be a score checker.")]
    [InlineData("I am not willing to be a score checker.")]
    public void Page02Post_WhenModelIsValid_PersistsScorecheckerPreference(string scorecheckerPreference)
    {
        // Arrange
        var repository = CreateRepositoryForAvailableState();
        using var controller = CreateController(repository.Object);

        var viewData = new Page02ViewData
        {
            FirstName = "Alex",
            LastName = "Judge",
            Address = "123 Main St",
            City = "Fairfax",
            State = "VA",
            ZipCode = "22031",
            EveningPhone = "703-555-1111",
            DaytimePhone = "703-555-2222",
            EmailAddress = "alex@example.com",
            ProblemChoice1 = "1",
            HasChildrenCompeting = "No",
            YearsOfLongTermJudgingExperience = "3",
            YearsOfSpontaneousJudgingExperience = "2",
            WillingToBeScorechecker = scorecheckerPreference,
            SelectedTshirtSize = "M",
            WantsCeuCredit = "No",
            TshirtSizes = [],
            ProblemChoices = []
        };

        // Act
        var result = controller.Page02(42, viewData);

        // Assert
        var redirect = result.Should().BeOfType<RedirectToActionResult>().Subject;
        redirect.ActionName.Should().Be("Page03");
        redirect.RouteValues.Should().NotBeNull();
        redirect.RouteValues!["id"].Should().Be(42);

        repository.Verify(
            r => r.UpdateJudge(
                42,
                2,
                It.Is<Judge>(judge => judge.WillingToBeScorechecker == scorecheckerPreference)),
            Times.Once);
    }

    private static JudgesRegistrationController CreateController(IOdysseyRepository repository)
    {
        var controller = new JudgesRegistrationController(repository);

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Host = new HostString("www.novanorth.org");

        var actionContext = new ActionContext(httpContext, new RouteData(), new ControllerActionDescriptor());
        controller.ControllerContext = new ControllerContext(actionContext);

        var urlHelper = new Mock<IUrlHelper>();
        urlHelper.SetupGet(x => x.ActionContext).Returns(actionContext);
        urlHelper.Setup(x => x.Content(It.IsAny<string>())).Returns((string value) => value);
        urlHelper.Setup(x => x.RouteUrl(It.IsAny<UrlRouteContext>())).Returns(string.Empty);
        controller.Url = urlHelper.Object;

        return controller;
    }

    private static Mock<IOdysseyRepository> CreateRepositoryForAvailableState()
    {
        var now = DateTime.Now;

        var config = new Dictionary<string, string>
        {
            ["JudgesRegistrationOpenDateTime"] = now.AddDays(-1).ToString("O"),
            ["JudgesRegistrationCloseDateTime"] = now.AddDays(1).ToString("O"),
            ["IsJudgesRegistrationDown"] = "false",
            ["HomePage"] = "https://www.novanorth.org"
        };

        var repository = new Mock<IOdysseyRepository>();
        repository.SetupGet(r => r.Config).Returns(config);
        repository.SetupGet(r => r.RegionName).Returns("NoVA North");
        repository.SetupGet(r => r.RegionNumber).Returns("9");
        repository.SetupGet(r => r.TournamentInfo).Returns(new Event { EventName = "NoVA North" });

        return repository;
    }
}
