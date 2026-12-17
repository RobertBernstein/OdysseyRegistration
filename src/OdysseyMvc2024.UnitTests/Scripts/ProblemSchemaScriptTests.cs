using FluentAssertions;

namespace OdysseyMvc2024.UnitTests.Scripts;

public sealed class ProblemSchemaScriptTests
{
    [Fact]
    public void ProblemTableScript_ContainsOnlyThreeProblemColumns()
    {
        // Arrange
        string problemTableScriptPath = ResolveWorkspacePath(
            Path.Combine("src", "Odyssey.Database", "dbo", "Tables", "Problem.sql"),
            Path.Combine("Odyssey.Database", "dbo", "Tables", "Problem.sql"));
        string scriptContent = File.ReadAllText(problemTableScriptPath);

        // Act
        int tableStart = scriptContent.IndexOf("CREATE TABLE [dbo].[Problem](", StringComparison.OrdinalIgnoreCase);
        int tableEnd = scriptContent.IndexOf("CONSTRAINT [PK_problem]", tableStart, StringComparison.OrdinalIgnoreCase);

        // Assert
        tableStart.Should().BeGreaterThanOrEqualTo(0);
        tableEnd.Should().BeGreaterThan(tableStart);

        string createTableColumnsBlock = scriptContent[tableStart..tableEnd];

        createTableColumnsBlock.Should().Contain("[ProblemID]");
        createTableColumnsBlock.Should().Contain("[ProblemCategory]");
        createTableColumnsBlock.Should().Contain("[ProblemName]");

        createTableColumnsBlock.Should().NotContain("[ProblemDescription]");
        createTableColumnsBlock.Should().NotContain("[Divisions]");
        createTableColumnsBlock.Should().NotContain("[CostLimit]");
        createTableColumnsBlock.Should().NotContain("[ProblemCaptainID]");
        createTableColumnsBlock.Should().NotContain("[PCFirstName]");
        createTableColumnsBlock.Should().NotContain("[PCLastName]");
        createTableColumnsBlock.Should().NotContain("[PCAddress]");
        createTableColumnsBlock.Should().NotContain("[PCCity]");
        createTableColumnsBlock.Should().NotContain("[PCStateOrProvince]");
        createTableColumnsBlock.Should().NotContain("[PCPostalCode]");
        createTableColumnsBlock.Should().NotContain("[PCWorkPhone]");
        createTableColumnsBlock.Should().NotContain("[PCHomePhone]");
        createTableColumnsBlock.Should().NotContain("[PCMobilePhone]");
        createTableColumnsBlock.Should().NotContain("[PCFaxNumber]");
        createTableColumnsBlock.Should().NotContain("[PCEmail1]");
        createTableColumnsBlock.Should().NotContain("[PCEmail2]");
        createTableColumnsBlock.Should().NotContain("[Notes]");
    }

    [Fact]
    public void InitScript_ProblemInsertsUseThreeColumnShape()
    {
        // Arrange
        string initScriptPath = ResolveWorkspacePath(
            Path.Combine("src", "init", "novanorth-prod.sql"),
            Path.Combine("init", "novanorth-prod.sql"));
        string scriptContent = File.ReadAllText(initScriptPath);

        // Assert
        scriptContent.Should().Contain("INSERT [dbo].[Problem] ([ProblemID], [ProblemCategory], [ProblemName])");
        scriptContent.Should().NotContain("INSERT [dbo].[Problem] ([ProblemID], [ProblemCategory], [ProblemName], [ProblemDescription]");
    }

    private static string ResolveWorkspacePath(string repositoryRootRelativePath, string srcRootRelativePath)
    {
        var currentDirectory = new DirectoryInfo(AppContext.BaseDirectory);

        while (currentDirectory != null)
        {
            string repositoryCandidate = Path.Combine(currentDirectory.FullName, repositoryRootRelativePath);
            if (File.Exists(repositoryCandidate))
            {
                return repositoryCandidate;
            }

            string srcRootCandidate = Path.Combine(currentDirectory.FullName, srcRootRelativePath);
            if (File.Exists(srcRootCandidate))
            {
                return srcRootCandidate;
            }

            currentDirectory = currentDirectory.Parent;
        }

        throw new InvalidOperationException($"Could not locate '{repositoryRootRelativePath}' or '{srcRootRelativePath}'.");
    }
}
