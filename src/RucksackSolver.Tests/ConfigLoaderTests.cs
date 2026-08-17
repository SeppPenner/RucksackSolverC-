// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ConfigLoaderTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the <see cref="ConfigLoader" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace RucksackSolver.Tests;

/// <summary>
/// A class to test the <see cref="ConfigLoader"/> class.
/// </summary>
[TestClass]
public class ConfigLoaderTests
{
    /// <summary>
    /// The configuration loader under test.
    /// </summary>
    private readonly IConfigLoader configLoader = new ConfigLoader();

    /// <summary>
    /// The directory the configuration files of a single test are written to.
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
    /// Checks whether the configuration that ships with the application can still be read.
    /// </summary>
    [TestMethod]
    public void LoadConfigurationReadsTheShippedConfiguration()
    {
        var config = this.configLoader.LoadConfiguration(TestDataProvider.ShippedConfigFileName);

        Assert.AreEqual(TestDataProvider.ShippedObjectCount, config.RucksackObjects.Count);
        Assert.AreEqual(232, config.RucksackObjects[0].Price);
        Assert.AreEqual(153, config.RucksackObjects[0].Weight);
    }

    /// <summary>
    /// Checks whether every object of the file is read with its price and its weight.
    /// </summary>
    [TestMethod]
    public void LoadConfigurationReadsEveryObjectOfTheFile()
    {
        var fileName = this.WriteConfigFile(
            """
            <?xml version="1.0" encoding="utf-8"?>
            <Config>
                <RucksackObjects>
                    <RucksackObject>
                        <Price>60</Price>
                        <Weight>10</Weight>
                    </RucksackObject>
                    <RucksackObject>
                        <Price>100</Price>
                        <Weight>20</Weight>
                    </RucksackObject>
                </RucksackObjects>
            </Config>
            """);

        var config = this.configLoader.LoadConfiguration(fileName);

        Assert.AreEqual(2, config.RucksackObjects.Count);
        Assert.AreEqual(60, config.RucksackObjects[0].Price);
        Assert.AreEqual(10, config.RucksackObjects[0].Weight);
        Assert.AreEqual(100, config.RucksackObjects[1].Price);
        Assert.AreEqual(20, config.RucksackObjects[1].Weight);
    }

    /// <summary>
    /// Checks whether a configuration without any object gives an empty list instead of a null reference.
    /// </summary>
    [TestMethod]
    public void LoadConfigurationReturnsAnEmptyListForAConfigurationWithoutObjects()
    {
        var fileName = this.WriteConfigFile(
            """
            <?xml version="1.0" encoding="utf-8"?>
            <Config>
                <RucksackObjects />
            </Config>
            """);

        var config = this.configLoader.LoadConfiguration(fileName);

        Assert.AreEqual(0, config.RucksackObjects.Count);
    }

    /// <summary>
    /// Checks whether a missing file ends in the exception of this application instead of an
    /// <see cref="FileNotFoundException"/> of the framework.
    /// </summary>
    [TestMethod]
    public void LoadConfigurationThrowsForAMissingFile()
    {
        var fileName = Path.Combine(this.testDirectory, "ThereIsNoSuchFile.xml");

        Assert.ThrowsExactly<ConfigNotProperlyLoadedException>(() => this.configLoader.LoadConfiguration(fileName));
    }

    /// <summary>
    /// Checks whether a file that isn't valid XML ends in the exception of this application.
    /// </summary>
    [TestMethod]
    public void LoadConfigurationThrowsForBrokenXml()
    {
        var fileName = this.WriteConfigFile("<Config><RucksackObjects>");

        Assert.ThrowsExactly<ConfigNotProperlyLoadedException>(() => this.configLoader.LoadConfiguration(fileName));
    }

    /// <summary>
    /// Checks whether the exception carries the exception of the framework as inner exception, the message box of
    /// the form shows the message of the outer one.
    /// </summary>
    [TestMethod]
    public void LoadConfigurationKeepsTheOriginalExceptionAsInnerException()
    {
        var fileName = this.WriteConfigFile("<NotAConfig />");

        var exception = Assert.ThrowsExactly<ConfigNotProperlyLoadedException>(() => this.configLoader.LoadConfiguration(fileName));

        Assert.IsNotNull(exception.InnerException);
        StringAssert.Contains(exception.Message, fileName);
    }

    /// <summary>
    /// Writes the given content into a configuration file of the test directory.
    /// </summary>
    /// <param name="content">The content of the file.</param>
    /// <returns>The full file name as <see cref="string"/>.</returns>
    private string WriteConfigFile(string content)
    {
        var fileName = Path.Combine(this.testDirectory, "RucksackObjects.xml");
        File.WriteAllText(fileName, content);
        return fileName;
    }
}
