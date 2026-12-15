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
    private readonly IReadOnlyList<Cart> carts;
    public UnitTest1(ITestOutputHelper outputHelper)
    {
        _outputHelper = outputHelper;
        carts = LoadCarts();
    }

    private IReadOnlyList<Cart> LoadCarts()
    {
        var directoryPath = Path.Combine(AppContext.BaseDirectory, "testfiles");

        Assert.True(Directory.Exists(directoryPath), $"Test data directory not found at: {directoryPath}");

        var filepaths = Directory.EnumerateFiles(directoryPath, "*.json", SearchOption.TopDirectoryOnly)
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
            .ToList();

        Assert.NotEmpty(filepaths);

        var carts = new List<Cart>(filepaths.Count);

        foreach (var filepath in filepaths)
        {
            Cart? c;
            try
            {
                var json = File.ReadAllText(filepath);
                c = JsonSerializer.Deserialize<Cart>(json, JsonSerializerOptions.Web);
            }
            catch (JsonException ex)
            {
                _outputHelper.WriteLine($"JSON parsing failed in '{filepath}' at line {ex.LineNumber}: {ex.Message}");
                throw;
            }

            Assert.NotNull(c);
            carts.Add(c);
        }

        return carts;
    }

    [Fact]
    public void SumCartsTest()
    {
        
        var calculator = new Calculator();
        var total = calculator.SumCarts(carts);

        foreach (var cart in carts)
        {
            _outputHelper.WriteLine($"Cart id: {cart.GetId()}, Total: {cart.GetTotal()}");
        }

        _outputHelper.WriteLine($"Total sum: {total}");
        
        Assert.True(total >= 0);
    }

    [Fact]
    public void ModelsAreAppliedTest()
    {
        var cart = carts.FirstOrDefault();
        Assert.NotNull(cart);
        Assert.Equal(typeof(Cart), cart.GetType());
        _outputHelper.WriteLine($"Cart is {cart.GetType()}");
        var item = cart.GetItems().First();
        Assert.Equal(typeof(Item), item.GetType());
        _outputHelper.WriteLine($"Item is {item.GetType()}");
    }
}

