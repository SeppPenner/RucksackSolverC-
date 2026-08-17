// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ConfigLoader.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to load the configuration.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace RucksackSolver.Implementation;

/// <inheritdoc cref="IConfigLoader"/>
/// <summary>
/// A class to load the configuration.
/// </summary>
/// <seealso cref="IConfigLoader"/>
public class ConfigLoader : IConfigLoader
{
    /// <inheritdoc cref="IConfigLoader"/>
    /// <summary>
    /// Loads the configuration.
    /// </summary>
    /// <param name="fileName">The file name.</param>
    /// <returns>A <see cref="Config"/> object.</returns>
    /// <exception cref="ConfigNotProperlyLoadedException">Thrown if the file can't be read or doesn't contain a
    /// valid configuration. The caller shows the message, this class never opens a dialog itself.</exception>
    /// <seealso cref="IConfigLoader"/>
    public Config LoadConfiguration(string fileName)
    {
        try
        {
            var xDocument = XDocument.Load(fileName);
            return CreateObjectsFromString<Config>(xDocument) ?? new();
        }
        catch (Exception ex)
        {
            throw new ConfigNotProperlyLoadedException($"The configuration file {fileName} couldn't be loaded", ex);
        }
    }

    /// <summary>
    /// Creates a object of type <see cref="T"/> from the <see cref="string"/>.
    /// </summary>
    /// <typeparam name="T">The type parameter.</typeparam>
    /// <param name="xDocument">The x document.</param>
    /// <returns>A new object of type <see cref="T"/>.</returns>
    private static T? CreateObjectsFromString<T>(XDocument xDocument)
    {
        var xmlSerializer = new XmlSerializer(typeof(T));
        return (T?)xmlSerializer.Deserialize(new StringReader(xDocument.ToString()));
    }
}
