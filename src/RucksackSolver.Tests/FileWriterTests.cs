// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FileWriterTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the <see cref="FileWriter" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace RucksackSolver.Tests;

/// <summary>
/// A class to test the <see cref="FileWriter"/> class.
/// </summary>
[TestClass]
public class FileWriterTests
{
    /// <summary>
    /// The file writer under test.
    /// </summary>
    private readonly IFileWriter fileWriter = new FileWriter();

    /// <summary>
    /// The directory the files of a single test are written to.
    /// </summary>
    private string testDirectory = string.Empty;

    /// <summary>
    /// Creates an empty directory outside of the repository for the files of the running test.
    /// </summary>
    [TestInitialize]
    public void CreateTestDirectory()
    {
        this.testDirectory = Path.Combine(Path.GetTempPath(), $"RucksackSolver_{Guid.NewGuid():N}");
        Directory.CreateDirectory(this.testDirectory);
    }

    /// <summary>
    /// Removes the directory of the finished test.
    /// </summary>
    [TestCleanup]
    public void DeleteTestDirectory()
    {
        if (Directory.Exists(this.testDirectory))
        {
            Directory.Delete(this.testDirectory, true);
        }
    }

    /// <summary>
    /// Checks whether the header names a column for every object and every row of the table is written. The row of
    /// the first object used to be missing and the header was one column short.
    /// </summary>
    [TestMethod]
    public void WriteTableToFileWritesEveryObjectRow()
    {
        var fileName = Path.Combine(this.testDirectory, "Table.csv");
        var table = new[,]
        {
            { 0, 0, 0 },
            { 0, 11, 12 },
            { 0, 21, 22 }
        };

        this.fileWriter.WriteTableToFile(fileName, table);

        var lines = File.ReadAllLines(fileName);
        Assert.AreEqual(5, lines.Length);
        Assert.AreEqual("alpha,1,2", lines[1]);
        Assert.AreEqual("0,0,0", lines[2]);
        Assert.AreEqual("1,11,21", lines[3]);
        Assert.AreEqual("2,12,22", lines[4]);
    }

    /// <summary>
    /// Checks whether a table without any object gives a header and the column of the capacity values, the
    /// application must not fail on an empty configuration.
    /// </summary>
    [TestMethod]
    public void WriteTableToFileWritesTheHeaderForATableWithoutObjects()
    {
        var fileName = Path.Combine(this.testDirectory, "Table.csv");
        var table = new[,]
        {
            { 0, 0 }
        };

        this.fileWriter.WriteTableToFile(fileName, table);

        var lines = File.ReadAllLines(fileName);
        Assert.AreEqual(4, lines.Length);
        Assert.AreEqual("alpha", lines[1]);
        Assert.AreEqual("0", lines[2]);
        Assert.AreEqual("1", lines[3]);
    }

    /// <summary>
    /// Checks whether the timestamp line carries a readable time. The format string used to be the Oracle style
    /// HH24, which the framework wrote as the hour followed by the literal characters 2 and 4.
    /// </summary>
    [TestMethod]
    public void WriteSolutionToFileWritesAReadableTimestamp()
    {
        var fileName = Path.Combine(this.testDirectory, "Solution.txt");

        this.fileWriter.WriteSolutionToFile(fileName, GetSolution());

        var firstLine = File.ReadAllLines(fileName)[0];
        Assert.IsTrue(Regex.IsMatch(firstLine, @"^\d{2}\.\d{2}\.\d{4} \d{2}:\d{2}:\d{2}-\d{3}:$"), $"The timestamp line was '{firstLine}'.");
    }

    /// <summary>
    /// Checks whether the solution is written with its approach, its numbers and all of its objects.
    /// </summary>
    [TestMethod]
    public void WriteSolutionToFileWritesTheWholeSolution()
    {
        var fileName = Path.Combine(this.testDirectory, "Solution.txt");

        this.fileWriter.WriteSolutionToFile(fileName, GetSolution());

        var content = File.ReadAllText(fileName);
        StringAssert.Contains(content, "Dynamic Programming | value: 220, total weight: 50");
        StringAssert.Contains(content, "RucksackObject: Price: 120 | Weight: 30");
        StringAssert.Contains(content, "RucksackObject: Price: 100 | Weight: 20");
    }

    /// <summary>
    /// Checks whether a second run is appended instead of replacing the file, that is what the timestamp line is
    /// for.
    /// </summary>
    [TestMethod]
    public void WriteSolutionToFileAppendsToAnExistingFile()
    {
        var fileName = Path.Combine(this.testDirectory, "Solution.txt");

        this.fileWriter.WriteSolutionToFile(fileName, GetSolution());
        this.fileWriter.WriteSolutionToFile(fileName, GetSolution());

        var content = File.ReadAllText(fileName);
        Assert.AreEqual(2, Regex.Matches(content, "Dynamic Programming").Count);
    }

    /// <summary>
    /// Gets the solution written in the tests.
    /// </summary>
    /// <returns>A <see cref="RucksackSolution"/>.</returns>
    private static RucksackSolution GetSolution()
    {
        return new RucksackSolution
        {
            Approach = "Dynamic Programming",
            RucksackObjects = new List<RucksackObject>
            {
                new RucksackObject
                {
                    Price = 120,
                    Weight = 30
                },
                new RucksackObject
                {
                    Price = 100,
                    Weight = 20
                }
            },
            TotalWeight = 50,
            Value = 220
        };
    }
}
