using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using OdysseyMvc2024.Models;

namespace OdysseyMvc2024.UnitTests.Models;

public sealed class ProblemModelSchemaTests
{
    [Fact]
    public void ProblemEntity_MapsOnlyExpectedColumns()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<OdysseyEntities>()
            .UseSqlServer("Server=(local);Database=OdysseyRegistration;Integrated Security=True;TrustServerCertificate=True;")
            .Options;

        using var context = new OdysseyEntities(options);

        // Act
        var entityType = context.Model.FindEntityType(typeof(Problem));

        // Assert
        entityType.Should().NotBeNull();
        entityType!.GetTableName().Should().Be("Problem");

        var propertyNames = entityType.GetProperties()
            .Select(property => property.Name)
            .OrderBy(name => name)
            .ToArray();

        propertyNames.Should().Equal("ProblemCategory", "ProblemID", "ProblemName");

        entityType.FindPrimaryKey()!
            .Properties
            .Select(property => property.Name)
            .Should()
            .Equal("ProblemID");
    }
}
