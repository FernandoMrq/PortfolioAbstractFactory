namespace PortfolioAbstractFactory.Products;

/// <summary>
/// Abstract product A - part of the product family created by the Abstract Factory.
/// </summary>
public interface IAbstractProductA
{
    /// <summary>
    /// Performs the product-specific operation.
    /// </summary>
    /// <returns>A string describing the operation result.</returns>
    string Operation();
}
