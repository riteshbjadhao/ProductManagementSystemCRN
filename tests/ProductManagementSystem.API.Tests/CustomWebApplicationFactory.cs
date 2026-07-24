using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ProductManagementSystem.API.Tests;

public class CustomWebApplicationFactory<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Here you could mock DbContext or override services for testing purposes
            // Example: Swap SQL Server for an In-Memory Database
        });

        builder.UseEnvironment("Development");
    }
}
