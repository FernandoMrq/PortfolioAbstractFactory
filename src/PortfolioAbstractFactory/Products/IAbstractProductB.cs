namespace PortfolioAbstractFactory.Products;

/// <summary>
/// Abstract product B - part of the product family created by the Abstract Factory.
/// </summary>
public interface IAbstractProductB
{
    /// <summary>
    /// Performs the product-specific operation.
    /// </summary>
    /// <returns>A string describing the operation result.</returns>
    string Operation();
}
