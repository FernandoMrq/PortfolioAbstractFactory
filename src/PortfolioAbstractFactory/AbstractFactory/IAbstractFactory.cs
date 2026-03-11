using PortfolioAbstractFactory.Products;

namespace PortfolioAbstractFactory.AbstractFactory;

/// <summary>
/// Abstract factory interface - declares creation methods for a family of related products.
/// </summary>
public interface IAbstractFactory
{
    /// <summary>
    /// Creates a product of type A from this factory's product family.
    /// </summary>
    IAbstractProductA CreateProductA();

    /// <summary>
    /// Creates a product of type B from this factory's product family.
    /// </summary>
    IAbstractProductB CreateProductB();
}
