using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace PartsUnlimited.Tests;

/// <summary>Интеграционный тест: поднимает сайт в памяти и запрашивает главную страницу.</summary>
public class HomePageTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public HomePageTests(WebApplicationFactory<Program> factory) => _factory = factory;

    [Fact]
    public async Task HomePage_ReturnsCatalog()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/");
        var html = await response.Content.ReadAsStringAsync();

        response.EnsureSuccessStatusCode();
        Assert.Contains("Parts Unlimited", html);
        Assert.Contains("Тормозные колодки", html);
    }
}
