namespace CDCalc.Core;

public class Calculator
{
    public float SumCarts(IReadOnlyList<Cart> carts)
    {
        return carts.Sum(carts => carts.GetTotal());
    }
}