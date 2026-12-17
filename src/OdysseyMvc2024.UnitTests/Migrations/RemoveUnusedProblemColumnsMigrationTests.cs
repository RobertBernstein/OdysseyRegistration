using FluentAssertions;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using OdysseyMvc2024.Migrations;

namespace OdysseyMvc2024.UnitTests.Migrations;

public sealed class RemoveUnusedProblemColumnsMigrationTests
{
    [Fact]
    public void Up_DropsAllUnusedProblemColumns()
    {
        // Arrange
        var migration = new TestMigration();

        // Act
        var operations = migration.GetUpOperations();

        // Assert
        var dropColumns = operations.OfType<DropColumnOperation>().ToList();
        dropColumns.Should().HaveCount(17);
        dropColumns.Select(operation => operation.Table).Distinct().Should().Equal("Problem");
        dropColumns.Select(operation => operation.Name).Should().BeEquivalentTo(ExpectedRemovedColumns);
    }

    [Fact]
    public void Down_RecreatesAllUnusedProblemColumns()
    {
        // Arrange
        var migration = new TestMigration();

        // Act
        var operations = migration.GetDownOperations();

        // Assert
        var addColumns = operations.OfType<AddColumnOperation>().ToList();
        addColumns.Should().HaveCount(17);
        addColumns.Select(operation => operation.Table).Distinct().Should().Equal("Problem");
        addColumns.Select(operation => operation.Name).Should().BeEquivalentTo(ExpectedRemovedColumns);
    }

    private static readonly string[] ExpectedRemovedColumns =
    [
        "CostLimit",
        "Divisions",
        "Notes",
        "PCAddress",
        "PCCity",
        "PCEmail1",
        "PCEmail2",
        "PCFaxNumber",
        "PCFirstName",
        "PCHomePhone",
        "PCLastName",
        "PCMobilePhone",
        "PCPostalCode",
        "PCStateOrProvince",
        "PCWorkPhone",
        "ProblemCaptainID",
        "ProblemDescription"
    ];

    private sealed class TestMigration : RemoveUnusedProblemColumns
    {
        public List<MigrationOperation> GetUpOperations()
        {
            var migrationBuilder = new MigrationBuilder("SqlServer");
            Up(migrationBuilder);
            return migrationBuilder.Operations;
        }

        public List<MigrationOperation> GetDownOperations()
        {
            var migrationBuilder = new MigrationBuilder("SqlServer");
            Down(migrationBuilder);
            return migrationBuilder.Operations;
        }
    }
}
