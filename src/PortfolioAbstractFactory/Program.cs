using PortfolioAbstractFactory.AbstractFactory;
using PortfolioAbstractFactory.Factories;

Console.WriteLine("Abstract Factory Demo");
Console.WriteLine("--------------------");

IAbstractFactory factory1 = new ConcreteFactory1();
var productA1 = factory1.CreateProductA();
var productB1 = factory1.CreateProductB();
Console.WriteLine($"Factory 1 - Product A: {productA1.Operation()}");
Console.WriteLine($"Factory 1 - Product B: {productB1.Operation()}");

IAbstractFactory factory2 = new ConcreteFactory2();
var productA2 = factory2.CreateProductA();
var productB2 = factory2.CreateProductB();
Console.WriteLine($"Factory 2 - Product A: {productA2.Operation()}");
Console.WriteLine($"Factory 2 - Product B: {productB2.Operation()}");
