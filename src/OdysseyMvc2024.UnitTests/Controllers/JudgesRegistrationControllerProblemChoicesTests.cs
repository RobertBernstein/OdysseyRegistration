using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Routing;
using Moq;
using OdysseyMvc2024.Controllers;
using OdysseyMvc2024.Models;
using OdysseyMvc2024.ViewData.JudgesRegistration;

namespace OdysseyMvc2024.UnitTests.Controllers;

public sealed class JudgesRegistrationControllerProblemChoicesTests
{
    [Fact]
    public void Page02Get_UsesProblemIdAndProblemNameForProblemChoices()
    {
        // Arrange
        var repository = CreateRepositoryForAvailableState();
        using var controller = CreateController(repository.Object);

        // Act
        var result = controller.Page02(42);

        // Assert
        var viewResult = result.Should().BeOfType<ViewResult>().Subject;
        var model = viewResult.Model.Should().BeAssignableTo<Page02ViewData>().Subject;

        model.ProblemChoices.Should().ContainSingle(item => item.Value == "1" && item.Text == "Vehicle Challenge");
        model.ProblemChoices.Should().ContainSingle(item => item.Value == "2" && item.Text == "Technical Challenge");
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
        repository.SetupGet(r => r.ProblemChoices).Returns(
        [
            new Problem { ProblemID = 1, ProblemCategory = "Vehicle", ProblemName = "Vehicle Challenge" },
            new Problem { ProblemID = 2, ProblemCategory = "Technical", ProblemName = "Technical Challenge" }
        ]);

        return repository;
    }
}
