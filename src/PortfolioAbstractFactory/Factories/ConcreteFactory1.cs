using PortfolioAbstractFactory.AbstractFactory;
using PortfolioAbstractFactory.Products;

namespace PortfolioAbstractFactory.Factories;

/// <summary>
/// Concrete factory 1 - creates products from family 1.
/// </summary>
public class ConcreteFactory1 : IAbstractFactory
{

    public IAbstractProductA CreateProductA() => new ConcreteProductA1();


    public IAbstractProductB CreateProductB() => new ConcreteProductB1();
}
