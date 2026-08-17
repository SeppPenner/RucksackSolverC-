# Project rules for Claude

## What this is

RucksackSolver is a small Windows Forms application that solves the knapsack problem (rucksack
problem), once with plain dynamic programming and once with an FPTAS. The objects come from an XML
configuration file, the result is written to two files next to the executable. There is a
corresponding Java implementation in the repository `RucksackSolver-Java`, this one here is the C#
version. The repository is an application, it is **not** published as a NuGet package: no
`GeneratePackageOnBuild`, no push script. There is also no installer and no setup project.

One solution `src/RucksackSolver.sln` with exactly two projects:

- `src/RucksackSolver/RucksackSolver.csproj`, `OutputType` `WinExe`, `UseWindowsForms`, the whole
  application.
- `src/RucksackSolver.Tests/RucksackSolver.Tests.csproj`, MSTest, added in version 1.0.8.0.

Layout inside `src/RucksackSolver`:

- `Program.cs`: the entry point, starts the `Main` form. `Main.cs` plus `Main.Designer.cs` and
  `Main.resx`: the only form, a button to load the configuration, a numeric field for the capacity
  `B`, a combo box to choose the approach, a numeric field for the FPTAS parameter `K` and a button
  to calculate.
- `Implementation/RucksackSolver.cs` plus `Interfaces/IRucksackSolver.cs`: the algorithm.
  `Solve` fills the table and backtracks the solution, `SolveFptas` scales the prices down by `K`
  first. The private helpers `Init`, `InitFptas`, `FillTable`, `GetSolution`, `CalculateSolution`,
  `GetWeight`, `GetValue`, `GetFileNameTable` and `GetFileNameSolution` do one thing each, keep new
  logic in that shape.
- `Implementation/ConfigLoader.cs` plus `Interfaces/IConfigLoader.cs`: reads the XML configuration
  with `XDocument` and an `XmlSerializer`.
- `Implementation/FileWriter.cs` plus `Interfaces/IFileWriter.cs`: writes `Table.csv` and
  `Solution.txt`.
- `Implementation/Config.cs`, `Implementation/RucksackObject.cs`,
  `Implementation/RucksackSolution.cs`: the data types. `Config` is only the wrapper that carries
  the `RucksackObjects` list, it exists so that the XML root element `Config` can be deserialized.
- `Exceptions/ConfigNotProperlyLoadedException.cs`: thrown when the configuration cannot be read.
- `GlobalUsings.cs`: all usings of the project.
- `RucksackObjects.xml`, `License.txt`: copied to the output directory on every build.
  `Rucksack.ico`: the application icon.

Layout inside `src/RucksackSolver.Tests`:

- `RucksackSolverTests.cs`: the optimal solution, a capacity above the sum of the prices, the empty
  object list, a capacity of zero, a negative capacity, the two written files and the four FPTAS
  cases.
- `ConfigLoaderTests.cs`: the configuration shipped with the application, a written file, a
  configuration without objects, a missing file, broken XML and the inner exception.
- `FileWriterTests.cs`: the rows of the table, a table without objects, the timestamp, the written
  solution and the appending.
- `TestDataProvider.cs`: the three objects of the textbook example with the known optimum 220 at a
  capacity of 50, used by the solver tests.
- `GlobalUsings.cs`: all usings of the test project.
- The project has no own copy of `RucksackObjects.xml`. It links the file of the application
  project as `TestData\RucksackObjects.xml` with `CopyToOutputDirectory=Always`, so that a broken
  shipped configuration fails a test instead of only failing at runtime.

Repository root: `README.md` (the only user documentation, with the configuration sample and the
screenshot), `Changelog.md`, `License.txt` (MIT), `Screenshot.PNG`, `.gitignore` and
`.gitattributes`. `src` additionally holds `.editorconfig` and a second copy of `Rucksack.ico` and
`RucksackObjects.xml`. There is no `Updating.md`, no `HowToUse.md` and no `.github` folder.

## Build

```powershell
dotnet build src/RucksackSolver.sln -c Release
```

```powershell
dotnet test src/RucksackSolver.sln -c Release
```

- Single target framework `net10.0-windows` in both projects, no multi-targeting.
  `RuntimeIdentifiers` is `win-x64` in the application. Both projects are Windows only, the test
  project sets `UseWindowsForms` as well because it references a Windows Forms executable.
- All build properties live directly in the two `.csproj` files and are duplicated there. There is
  **no** `Directory.Build.props` in this repository.
- `TreatWarningsAsErrors` is enabled, so every warning breaks the build, NuGet warnings (`NU****`)
  from restore included. A clean build reports zero warnings, keep it that way.
- `NU1803` (HTTP source usage during restore) is the one warning suppressed via `NoWarn`. Fix
  warnings instead of extending that list. `NuGetAudit` and `NuGetAuditMode=all` are on, so a
  vulnerable transitive package fails the build too.
- Versions come from GitVersion.MsBuild out of the git tags, for example `1.0.8-1` for the first
  commit after tag `1.0.7`. Never edit a version property or an assembly version by hand.
- There is no publish script, no setup project and no installer. The application is framework
  dependent, a target machine needs the installed .NET 10 desktop runtime.
- Restore needs nuget.org. If a private feed is configured globally on the machine and answers 404
  for public packages, restore fails with `NU1301`. Then build with an explicit source:
  `dotnet build src/RucksackSolver.sln --source https://api.nuget.org/v3/index.json`.
- Tests are MSTest, in the single test project `src/RucksackSolver.Tests`, which follows the same
  package set as the sibling repositories: `Microsoft.NET.Test.Sdk`, `MSTest.TestAdapter`,
  `MSTest.TestFramework`, `coverlet.collector` and `GitVersion.MsBuild`. `dotnet test` runs 21
  tests, they need no network and no fixture outside the repository. The tests of `ConfigLoader`
  and `FileWriter` write into their own directory below `Path.GetTempPath()` and delete it
  afterwards. The solver tests are the exception, `RucksackSolver` writes `Table.csv` and
  `Solution.txt` next to its own assembly, so those two files appear in the output directory of the
  test project and are deleted before and after every test. Never claim a test run happened without
  running it.
- Beyond the tests, a behaviour change is verified by running the application: load
  `RucksackObjects.xml`, calculate, and check `Solution.txt` and `Table.csv` next to the
  executable.

## Code conventions

Follow the surrounding code, it is consistent throughout every file except the designer file:

- File header comment block with `<copyright file="..." company="Hämmer Electronics">` and a
  `<summary>`, then the file-scoped namespace.
- XML doc comments on every type and every member, private members included, no exceptions.
  Implementations of an interface member additionally carry `<inheritdoc cref="..."/>` and
  `<seealso cref="..."/>` pointing at that interface.
- `Nullable`, `ImplicitUsings` and `LangVersion latest` are enabled.
- New `using` directives go into `GlobalUsings.cs`, inside the existing
  `#pragma warning disable IDE0065` block, never at the top of a file. The editorconfig requires
  usings inside the namespace (`csharp_using_directive_placement=inside_namespace:warning`), which
  global usings cannot satisfy, that is what the pragma is for. Do not add other pragmas. The
  comment text in that block is German because Visual Studio generated it, leave it alone.
- Fields, properties, methods and events are always accessed with `this.` qualification
  (`dotnet_style_qualification_for_*` at severity `warning`).
- String literals shown to the user are written as verbatim strings (`@"Calculate"`), that is the
  ReSharper convention this code was written with.
- `src/.editorconfig` also enforces braces everywhere, no multiple blank lines, four spaces, CRLF,
  UTF-8, file scoped namespaces, `System` usings sorted first and `IDE0005` as warning. Analyzer
  warnings are fixed, not silenced.
- `Main.Designer.cs` follows none of this, it is generated by the Windows Forms designer and has
  German comments and no `this.`-free style. Do not reformat it by hand, the designer would undo
  it.

## Known quirks

Do not silently "clean up" these, they are existing behaviour:

- **Namespace and class share the name `RucksackSolver`.** The project, the root namespace and the
  solver class are all called `RucksackSolver`, which is why `Main.cs` has to write
  `new Implementation.RucksackSolver()`. Inside a namespace below `RucksackSolver` the same trick
  works, plain `RucksackSolver` there is the namespace, not the class.
- **`RucksackObjects.xml` and `Rucksack.ico` exist twice.** Once in `src` and once in
  `src/RucksackSolver`. Only the copies inside the project folder are used, the project file copies
  the XML to the output directory and the icon is referenced as `ApplicationIcon`. The two files in
  `src` are leftovers, but they are tracked, so leave them alone.
- **The output files are written next to the executable.** `GetFileNameTable` and
  `GetFileNameSolution` build their path from `Assembly.GetExecutingAssembly().Location`, not from
  the current directory. The application never asks where to write.
- **Both output files are appended, not overwritten.** `FileWriter` uses `File.AppendText` and
  writes a timestamp line before every block, so a second run adds to `Table.csv` and
  `Solution.txt` instead of replacing them.
- **The FPTAS reports scaled prices.** `SolveFptas` divides every price by `K` before filling the
  table, and the returned solution carries those divided prices, so its `Value` is roughly the real
  value divided by `K`. That is the point of the approximation scheme, the selected objects are
  what matters, not the number. The scaling happens on copies, the objects handed in by the caller
  keep their prices.
- **`B` decides the size of the table.** The table is indexed by the weight, so `Init` allocates
  `objectCount + 1` times `B + 1` integers and `Table.csv` gets one line per capacity value. The
  numeric field of the form allows up to 1000000, which is 36 MB of table and a million lines of
  CSV for eight objects. That is slow but correct, do not size the table by the prices again.
- **Nothing below the form opens a dialog.** `ConfigLoader` throws a
  `ConfigNotProperlyLoadedException`, the form catches it and shows the message box. Keep it that
  way, a message box inside `Implementation` would block the tests with a modal window.
- **`Config` is never null.** `Main.config` is initialized with `new()` and `ConfigLoader` either
  returns a configuration or throws, so an empty configuration means an empty object list, not a
  null reference. `ButtonCalculateClick` therefore checks the object count, not the reference.
- **The application prints nothing.** It is a `WinExe` without console output. Judge a run by the
  two written files and by the message box, not by stdout.
- **AppVeyor badge without CI in the repository.** `README.md` links an AppVeyor build that is
  configured outside of this repository. There is no pipeline file here.
- **`src/RucksackSolver.sln.DotSettings`** is tracked and holds nothing but a ReSharper user
  dictionary (`FPTAS`, `H_00E4mmer`). Leave it alone.
- **`.gitattributes` sets `* text=auto`**, every rule of the Visual Studio template below it is
  commented out. Any binary file that must not be normalized needs its own rule.

## Releasing

1. Make the change.
2. Add an entry at the top of `Changelog.md` in the existing format:
   `* **Version 1.0.8.0 (2026-08-17)** : Short description.`
3. Commit that.
4. Tag the commit with the plain version number, no `v` prefix (`1.0.8`, `1.0.7`, ...). The existing
   tags are lightweight tags, create new ones the same way.
5. Push the commits and the tag.

The version in the `Changelog.md` has four parts (`1.0.8.0`), the tag has three (`1.0.8`).
GitVersion turns the tag into the assembly version, which the form shows in its title bar via
`Application.ProductVersion`, so an untagged commit produces a title like
`RucksackSolver 1.0.8-1+Branch.master.Sha...`. There is no installer to build and no package to
push, so the release ends with the push.

## Git

- **Never amend a commit.** No `git commit --amend`, not for a typo in the message, not to add a
  forgotten file, not even when the commit is still local. Write a follow-up commit instead. The
  release versions come from tags on exact commits, an amended commit leaves its tag pointing at a
  commit that no longer exists in the branch.

## Writing style

- Commit messages are written **in English only**: short, precise subject line, explanatory body
  when needed.
- Code comments and comments in project files such as `.csproj` are **always English**, regardless
  of the language used in the conversation.
- **No em dashes or en dashes** (`—`, `–`), neither in prose, commit messages, code comments nor
  documentation. Use a regular hyphen, comma, colon, parentheses or a separate sentence.
- German texts (documentation, chat replies) always use real umlauts and ß, never ASCII
  transliterations such as `ae`, `oe`, `ue` or `ss`. Identifiers, file names and configuration keys
  stay unchanged where umlauts are technically undesirable.
