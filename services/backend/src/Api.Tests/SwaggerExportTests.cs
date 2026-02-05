using Microsoft.AspNetCore.Mvc.Testing;

namespace Api.Tests;

public class SwaggerExportTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public SwaggerExportTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task ExportSwaggerJson()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/swagger/v1/swagger.json");
        response.EnsureSuccessStatusCode();
        var swaggerJson = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.NotNull(swaggerJson);
        Assert.NotEmpty(swaggerJson);

        // Basic check to ensure new endpoints are present
        Assert.Contains("/people/{id}", swaggerJson);
        Assert.Contains("get", swaggerJson); 
        Assert.Contains("put", swaggerJson); 
        Assert.Contains("delete", swaggerJson); 

        // Export to contracts folder
        // Only works if running from the project root or test context, adjusted relative path
        var contractsPath = Path.Combine(Directory.GetCurrentDirectory(), "../../../../../../../contracts/swagger.json");
        // Ensure absolute path resolution for stability in CI/Local
        contractsPath = Path.GetFullPath(contractsPath);
        
        Directory.CreateDirectory(Path.GetDirectoryName(contractsPath)!);
        await File.WriteAllTextAsync(contractsPath, swaggerJson);
    }
}
