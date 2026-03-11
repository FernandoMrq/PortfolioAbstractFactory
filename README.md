# PortfolioAbstractFactory

A .NET 10 console application demonstrating the **Abstract Factory** design pattern.

## Overview

This project showcases the Abstract Factory pattern, which provides an interface for creating families of related or dependent objects without specifying their concrete classes. It promotes loose coupling and ensures that products from the same family are used together.

## Project Structure

```
PortfolioAbstractFactory/
├── src/
│   └── PortfolioAbstractFactory/
│       ├── AbstractFactory/       # Abstract factory interface
│       │   └── IAbstractFactory.cs
│       ├── Factories/             # Concrete factories
│       │   ├── ConcreteFactory1.cs
│       │   └── ConcreteFactory2.cs
│       └── Products/              # Product families
│           ├── IAbstractProductA.cs
│           ├── IAbstractProductB.cs
│           ├── ConcreteProductA1.cs
│           ├── ConcreteProductA2.cs
│           ├── ConcreteProductB1.cs
│           └── ConcreteProductB2.cs
└── tests/
    └── PortfolioAbstractFactory.Tests/
```

## Abstract Factory Pattern

- **IAbstractFactory**: Interface with `CreateProductA()` and `CreateProductB()` methods
- **ConcreteFactory1 / ConcreteFactory2**: Implement the factory, each returning products from its own family
- **IAbstractProductA / IAbstractProductB**: Interfaces for the product types
- **ConcreteProductA1, ConcreteProductB1**: Family 1 products
- **ConcreteProductA2, ConcreteProductB2**: Family 2 products

The client depends only on the abstract factory and product interfaces, not on concrete types. Each factory ensures that all created products belong to the same family.

```mermaid
classDiagram
    IAbstractFactory <|.. ConcreteFactory1
    IAbstractFactory <|.. ConcreteFactory2
    IAbstractProductA <|.. ConcreteProductA1
    IAbstractProductA <|.. ConcreteProductA2
    IAbstractProductB <|.. ConcreteProductB1
    IAbstractProductB <|.. ConcreteProductB2
    IAbstractFactory --> IAbstractProductA : CreateProductA
    IAbstractFactory --> IAbstractProductB : CreateProductB
    ConcreteFactory1 --> ConcreteProductA1
    ConcreteFactory1 --> ConcreteProductB1
    ConcreteFactory2 --> ConcreteProductA2
    ConcreteFactory2 --> ConcreteProductB2
```

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

## Commands

```bash
# Build
dotnet build

# Run
dotnet run --project src/PortfolioAbstractFactory/PortfolioAbstractFactory.csproj

# Test
dotnet test
```

## Sample Output

```
Abstract Factory Demo
--------------------
Factory 1 - Product A: Result of ConcreteProductA1
Factory 1 - Product B: Result of ConcreteProductB1
Factory 2 - Product A: Result of ConcreteProductA2
Factory 2 - Product B: Result of ConcreteProductB2
```
