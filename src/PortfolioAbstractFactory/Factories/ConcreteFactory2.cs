using PortfolioAbstractFactory.AbstractFactory;
using PortfolioAbstractFactory.Products;

namespace PortfolioAbstractFactory.Factories;

/// <summary>
/// Concrete factory 2 - creates products from family 2.
/// </summary>
public class ConcreteFactory2 : IAbstractFactory
{

    public IAbstractProductA CreateProductA() => new ConcreteProductA2();


    public IAbstractProductB CreateProductB() => new ConcreteProductB2();
}
