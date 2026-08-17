// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TestDataProvider.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to provide the test data used in the tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace RucksackSolver.Tests;

/// <summary>
/// A class to provide the test data used in the tests.
/// </summary>
public static class TestDataProvider
{
    /// <summary>
    /// The capacity that belongs to the objects of <see cref="GetRucksackObjects"/>. It is chosen so that the
    /// optimal solution is known: the second and the third object, together 50 of weight and 220 of value.
    /// </summary>
    public const int Capacity = 50;

    /// <summary>
    /// The optimal value for <see cref="GetRucksackObjects"/> and <see cref="Capacity"/>.
    /// </summary>
    public const int OptimalValue = 220;

    /// <summary>
    /// The number of objects the configuration shipped with the application contains.
    /// </summary>
    public const int ShippedObjectCount = 8;

    /// <summary>
    /// The configuration file that is copied next to the test assembly from the application project.
    /// </summary>
    public static readonly string ShippedConfigFileName = Path.Combine(AppContext.BaseDirectory, "TestData", "RucksackObjects.xml");

    /// <summary>
    /// Gets the <see cref="List{T}"/> of <see cref="RucksackObject"/>s used in the solver tests. The three objects
    /// are the textbook example of the knapsack problem, their optimal solution is known without running the
    /// algorithm.
    /// </summary>
    /// <returns>A <see cref="List{T}"/> of <see cref="RucksackObject"/>s.</returns>
    public static List<RucksackObject> GetRucksackObjects()
    {
        return new List<RucksackObject>
        {
            new RucksackObject
            {
                Price = 60,
                Weight = 10
            },
            new RucksackObject
            {
                Price = 100,
                Weight = 20
            },
            new RucksackObject
            {
                Price = 120,
                Weight = 30
            }
        };
    }
}
