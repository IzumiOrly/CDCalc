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
    private readonly Cart cart;
    public UnitTest1(ITestOutputHelper outputHelper)
    {
        _outputHelper = outputHelper;
        cart = LoadCart();
    }

    private Cart LoadCart()
    {
        var filepath = Path.Combine(AppContext.BaseDirectory, "testfiles/test-cart-1.json");
        
        Assert.True(File.Exists(filepath), $"Test data file not found at: {filepath}");

        Cart? c;
        try
        {
            var json = File.ReadAllText(filepath);
            c = JsonSerializer.Deserialize<Cart>(json, JsonSerializerOptions.Web);
        }
        catch (JsonException ex)
        {
            _outputHelper.WriteLine($"JSON parsing failed at line {ex.LineNumber}: {ex.Message}");
            throw; 
        }

        Assert.NotNull(c);
        return c;
    }

    [Fact]
    public void SumCartsTest()
    {
        
        var carts = new List<Cart> { cart };
        var calculator = new Calculator();
        var total = calculator.SumCarts(carts);

        _outputHelper.WriteLine($"Total: {total}");
        
        Assert.True(total >= 0);
    }

    [Fact]
    public void ModelsAreAppliedTest()
    {
        Assert.NotNull(cart);
        Assert.Equal(typeof(Cart), cart.GetType());
        _outputHelper.WriteLine($"Cart is {cart.GetType()}");
        var item = cart.GetItems().First();
        Assert.Equal(typeof(Item), item.GetType());
        _outputHelper.WriteLine($"Item is {item.GetType()}");
    }
}

