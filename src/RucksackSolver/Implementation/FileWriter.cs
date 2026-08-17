// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FileWriter.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to write files.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace RucksackSolver.Implementation;

/// <inheritdoc cref="IFileWriter"/>
/// <summary>
/// A class to write files.
/// </summary>
/// <seealso cref="IFileWriter"/>
public class FileWriter : IFileWriter
{
    /// <inheritdoc cref="IFileWriter"/>
    /// <summary>
    /// Writes the table to a file.
    /// </summary>
    /// <param name="fileName">The file name.</param>
    /// <param name="table">The table.</param>
    /// <seealso cref="IFileWriter"/>
    public void WriteTableToFile(string fileName, int[,] table)
    {
        var rowCount = table.GetLength(0);
        var columnCount = table.GetLength(1);
        using var file = File.AppendText(fileName);
        file.WriteLine(GetTimestamp() + ":");
        var header = new StringBuilder("alpha");

        for (var row = 1; row < rowCount; row++)
        {
            header.Append(',').Append(row);
        }

        file.WriteLine(header.ToString());

        for (var col = 0; col < columnCount; col++)
        {
            var line = new StringBuilder();
            line.Append(col);

            for (var row = 1; row < rowCount; row++)
            {
                line.Append(',').Append(table[row, col]);
            }

            file.WriteLine(line.ToString());
        }
    }

    /// <inheritdoc cref="IFileWriter"/>
    /// <summary>
    /// Writes the solution to a file.
    /// </summary>
    /// <param name="fileName">The file name.</param>
    /// <param name="solution">The solution.</param>
    /// <seealso cref="IFileWriter"/>
    public void WriteSolutionToFile(string fileName, RucksackSolution solution)
    {
        using var file = File.AppendText(fileName);
        file.WriteLine(GetTimestamp() + ":");
        file.WriteLine(solution.ToString());
    }

    /// <summary>
    /// Gets the timestamp that separates the blocks of two runs inside the appended files.
    /// </summary>
    /// <returns>The timestamp as <see cref="string"/>.</returns>
    private static string GetTimestamp()
    {
        return DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss-fff", CultureInfo.InvariantCulture);
    }
}
