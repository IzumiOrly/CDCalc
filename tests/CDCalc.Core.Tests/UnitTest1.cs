using System.Text.Json;
using Xunit.Abstractions;
using Xunit.Sdk;


namespace CDCalc.Core.Tests;

using System.Text.Json;
using Xunit;
using Xunit.Abstractions;

public class UnitTest1
{
    private readonly ITestOutputHelper _outputHelper;

    public UnitTest1(ITestOutputHelper outputHelper)
    {
        _outputHelper = outputHelper;
    }

    [Fact]
    public void Test1()
    {
        var filepath = Path.Combine(AppContext.BaseDirectory, "testfiles/test-cart-1.json");
        
        Assert.True(File.Exists(filepath), $"Test data file not found at: {filepath}");

        Cart? cart;
        try
        {
            var json = File.ReadAllText(filepath);
            cart = JsonSerializer.Deserialize<Cart>(json, JsonSerializerOptions.Web);
        }
        catch (JsonException ex)
        {
            _outputHelper.WriteLine($"JSON parsing failed at line {ex.LineNumber}: {ex.Message}");
            throw; 
        }

        Assert.NotNull(cart);

        var carts = new List<Cart> { cart };
        var calculator = new Calculator();
        var total = calculator.SumCarts(carts);

        _outputHelper.WriteLine($"Total: {total}");
        
        Assert.True(total >= 0);
    }
}

