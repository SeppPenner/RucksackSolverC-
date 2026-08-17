// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RucksackSolverTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the <see cref="Implementation.RucksackSolver" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace RucksackSolver.Tests;

/// <summary>
/// A class to test the <see cref="Implementation.RucksackSolver"/> class.
/// </summary>
[TestClass]
public class RucksackSolverTests
{
    /// <summary>
    /// The directory the solver writes its two files to. The solver builds that path from the location of its own
    /// assembly, which is the output directory of the test project while the tests run.
    /// </summary>
    private static readonly string OutputDirectory = Path.GetDirectoryName(typeof(Implementation.RucksackSolver).Assembly.Location) ?? string.Empty;

    /// <summary>
    /// The rucksack solver under test.
    /// </summary>
    private readonly IRucksackSolver rucksackSolver = new Implementation.RucksackSolver();

    /// <summary>
    /// Removes the files of an earlier test, they are appended and would otherwise grow with every run.
    /// </summary>
    [TestInitialize]
    public void DeleteOutputFilesBeforeTheTest()
    {
        DeleteOutputFiles();
    }

    /// <summary>
    /// Removes the files the finished test has written, so that a test run leaves nothing behind.
    /// </summary>
    [TestCleanup]
    public void DeleteOutputFilesAfterTheTest()
    {
        DeleteOutputFiles();
    }

    /// <summary>
    /// Checks whether the known optimal solution of the textbook example is found.
    /// </summary>
    [TestMethod]
    public void SolveReturnsTheOptimalSolution()
    {
        var solution = this.rucksackSolver.Solve(TestDataProvider.GetRucksackObjects(), TestDataProvider.Capacity);

        Assert.AreEqual(TestDataProvider.OptimalValue, solution.Value, 0d);
        Assert.AreEqual(TestDataProvider.Capacity, solution.TotalWeight, 0d);
        Assert.AreEqual("Dynamic Programming", solution.Approach);

        // The solution is collected while walking the table from the last object upwards, so the objects come back
        // in reverse order.
        CollectionAssert.AreEqual(new[] { 120, 100 }, solution.RucksackObjects.Select(rucksackObject => rucksackObject.Price).ToArray());
    }

    /// <summary>
    /// Checks whether a capacity that is bigger than the sum of the prices works. The table is indexed by the
    /// weight, sizing it by the prices made every such call end in an <see cref="IndexOutOfRangeException"/>.
    /// </summary>
    [TestMethod]
    public void SolveWorksForACapacityAboveTheSumOfThePrices()
    {
        var solution = this.rucksackSolver.Solve(TestDataProvider.GetRucksackObjects(), 2000);

        Assert.AreEqual(280d, solution.Value, 0d);
        Assert.AreEqual(60d, solution.TotalWeight, 0d);
        Assert.AreEqual(3, solution.RucksackObjects.Count);
    }

    /// <summary>
    /// Checks whether an empty object list gives an empty solution instead of an exception.
    /// </summary>
    [TestMethod]
    public void SolveReturnsAnEmptySolutionForAnEmptyObjectList()
    {
        var solution = this.rucksackSolver.Solve(new List<RucksackObject>(), TestDataProvider.Capacity);

        Assert.AreEqual(0, solution.RucksackObjects.Count);
        Assert.AreEqual(0d, solution.Value, 0d);
        Assert.AreEqual(0d, solution.TotalWeight, 0d);
    }

    /// <summary>
    /// Checks whether a capacity of zero gives an empty solution, no object fits into it.
    /// </summary>
    [TestMethod]
    public void SolveReturnsAnEmptySolutionForACapacityOfZero()
    {
        var solution = this.rucksackSolver.Solve(TestDataProvider.GetRucksackObjects(), 0);

        Assert.AreEqual(0, solution.RucksackObjects.Count);
        Assert.AreEqual(0d, solution.Value, 0d);
    }

    /// <summary>
    /// Checks whether a negative capacity is refused instead of ending in an exception of the array allocation.
    /// </summary>
    [TestMethod]
    public void SolveThrowsForANegativeCapacity()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => this.rucksackSolver.Solve(TestDataProvider.GetRucksackObjects(), -1));
    }

    /// <summary>
    /// Checks whether the two files are written next to the assembly of the solver.
    /// </summary>
    [TestMethod]
    public void SolveWritesTheTableAndTheSolutionFile()
    {
        this.rucksackSolver.Solve(TestDataProvider.GetRucksackObjects(), TestDataProvider.Capacity);

        Assert.IsTrue(File.Exists(Path.Combine(OutputDirectory, "Table.csv")));
        Assert.IsTrue(File.Exists(Path.Combine(OutputDirectory, "Solution.txt")));
    }

    /// <summary>
    /// Checks whether the FPTAS with a k value of one picks the same objects as the plain dynamic programming,
    /// dividing by one changes no price.
    /// </summary>
    [TestMethod]
    public void SolveFptasWithAKValueOfOneReturnsTheOptimalSolution()
    {
        var solution = this.rucksackSolver.SolveFptas(TestDataProvider.GetRucksackObjects(), TestDataProvider.Capacity, 1);

        Assert.AreEqual(TestDataProvider.OptimalValue, solution.Value, 0d);
        Assert.AreEqual(TestDataProvider.Capacity, solution.TotalWeight, 0d);
        Assert.AreEqual("Dynamic Programming with FPTAS", solution.Approach);
    }

    /// <summary>
    /// Checks whether the FPTAS picks the same objects with a bigger k value and reports their scaled prices.
    /// </summary>
    [TestMethod]
    public void SolveFptasReportsTheScaledValue()
    {
        var solution = this.rucksackSolver.SolveFptas(TestDataProvider.GetRucksackObjects(), TestDataProvider.Capacity, 10);

        Assert.AreEqual(22d, solution.Value, 0d);
        Assert.AreEqual(TestDataProvider.Capacity, solution.TotalWeight, 0d);
    }

    /// <summary>
    /// Checks whether the objects given to the FPTAS keep their prices. The scaling used to run on the objects of
    /// the caller, so a second call scaled the already scaled prices again.
    /// </summary>
    [TestMethod]
    public void SolveFptasLeavesThePricesOfTheGivenObjectsUnchanged()
    {
        var rucksackObjects = TestDataProvider.GetRucksackObjects();

        this.rucksackSolver.SolveFptas(rucksackObjects, TestDataProvider.Capacity, 10);
        var secondSolution = this.rucksackSolver.SolveFptas(rucksackObjects, TestDataProvider.Capacity, 10);

        CollectionAssert.AreEqual(new[] { 60, 100, 120 }, rucksackObjects.Select(rucksackObject => rucksackObject.Price).ToArray());
        Assert.AreEqual(22d, secondSolution.Value, 0d);
    }

    /// <summary>
    /// Checks whether a k value of zero is refused instead of ending in a division by zero.
    /// </summary>
    [TestMethod]
    public void SolveFptasThrowsForAKValueOfZero()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => this.rucksackSolver.SolveFptas(TestDataProvider.GetRucksackObjects(), TestDataProvider.Capacity, 0));
    }

    /// <summary>
    /// Deletes the two files the solver writes.
    /// </summary>
    private static void DeleteOutputFiles()
    {
        foreach (var fileName in new[] { "Table.csv", "Solution.txt" })
        {
            var fullFileName = Path.Combine(OutputDirectory, fileName);

            if (File.Exists(fullFileName))
            {
                File.Delete(fullFileName);
            }
        }
    }
}
