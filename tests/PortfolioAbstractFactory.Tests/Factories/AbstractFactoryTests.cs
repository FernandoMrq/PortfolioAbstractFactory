using PortfolioAbstractFactory.AbstractFactory;
using PortfolioAbstractFactory.Factories;
using PortfolioAbstractFactory.Products;

namespace PortfolioAbstractFactory.Tests.Factories;

public class AbstractFactoryTests
{
    [Fact]
    public void ConcreteFactory1_ShouldReturnProductsFromFamily1()
    {
        IAbstractFactory factory = new ConcreteFactory1();

        var productA = factory.CreateProductA();
        var productB = factory.CreateProductB();

        Assert.IsType<ConcreteProductA1>(productA);
        Assert.IsType<ConcreteProductB1>(productB);
        Assert.Equal("Result of ConcreteProductA1", productA.Operation());
        Assert.Equal("Result of ConcreteProductB1", productB.Operation());
    }

    [Fact]
    public void ConcreteFactory2_ShouldReturnProductsFromFamily2()
    {
        IAbstractFactory factory = new ConcreteFactory2();

        var productA = factory.CreateProductA();
        var productB = factory.CreateProductB();

        Assert.IsType<ConcreteProductA2>(productA);
        Assert.IsType<ConcreteProductB2>(productB);
        Assert.Equal("Result of ConcreteProductA2", productA.Operation());
        Assert.Equal("Result of ConcreteProductB2", productB.Operation());
    }

    [Fact]
    public void Products_ShouldReturnExpectedOperationResults()
    {
        var factory1 = new ConcreteFactory1();
        var factory2 = new ConcreteFactory2();

        Assert.Equal("Result of ConcreteProductA1", factory1.CreateProductA().Operation());
        Assert.Equal("Result of ConcreteProductB1", factory1.CreateProductB().Operation());
        Assert.Equal("Result of ConcreteProductA2", factory2.CreateProductA().Operation());
        Assert.Equal("Result of ConcreteProductB2", factory2.CreateProductB().Operation());
    }
}
