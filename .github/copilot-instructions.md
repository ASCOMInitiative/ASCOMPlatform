# ASCOM Platform

Windows-only COM/.NET framework that lets astronomy applications talk to device drivers (telescope, camera, dome, focuser, etc.). This repo builds the Platform installer: core libraries, simulators, hubs, driver templates and native astrometry DLLs. `develop` is the working branch (release candidates); `main` is for releases.

## Build and test

Most projects are old-style .NET Framework or C++ projects, so use Visual Studio MSBuild rather than `dotnet build`. Use **VS 2022** MSBuild: VS 2026 fails on `ASCOM.DriverAccess` (`System.Threading.Tasks` not found for net35).

```powershell
$msb = 'C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe'

# Single project (plus its references). SolutionDir, with trailing backslash, is needed by post-build steps.
& $msb 'ASCOM.DriverAccess\ASCOM.DriverAccess.csproj' /restore /p:Configuration=Debug "/p:SolutionDir=$PWD\"
```

The release script builds `ASCOM Platform.sln` with `Platform="Mixed Platforms"` and then `Platform=x64`. Some projects/configurations set `RegisterForComInterop`, which needs elevation and changes the machine's COM registrations.

`Build Process\build.cmd` is the signed release build. It clones fresh copies from GitHub (so local changes are ignored) and needs InstallAware, Sandcastle Help File Builder, MSBuild Community Tasks and a code-signing certificate. Don't use it to validate changes.

There is no separate lint step; style settings are in `.editorconfig`.

### Tests

`PlatformUnitTests` (xunit.v3, so it builds as an `.exe`) is the only unit test project in the main solution.

```powershell
& $msb 'PlatformUnitTests\PlatformUnitTests.csproj' /restore /p:Configuration=Debug "/p:SolutionDir=$PWD\"

$vstest = 'C:\Program Files\Microsoft Visual Studio\18\Community\Common7\IDE\Extensions\TestPlatform\vstest.console.exe'
# All tests
& $vstest 'PlatformUnitTests\bin\Debug\PlatformUnitTests.exe'
# One class; append .MethodName to run a single test
& $vstest 'PlatformUnitTests\bin\Debug\PlatformUnitTests.exe' /TestCaseFilter:"FullyQualifiedName~PlatformUnitTests.UtilTests"
```

Many are integration tests: they need an installed ASCOM Platform with its simulators (`ASCOM.Simulator.*`) and use the real Profile store. `SwitchAsync` also depends on the Switch simulator's saved settings; if switch 10 does not start at value 0, those tests fail on their first assertions.

New test files must be added to the `<Compile Include>` list in the `.csproj`.

## Architecture

**Core libraries** (installed in the GAC on users' machines):

- `ASCOM.Exceptions`: exception types shared by drivers and clients.
- `ASCOM.DeviceInterface` (assembly `ASCOM.DeviceInterfaces`): the COM interfaces every driver implements.
- `ASCOM.DriverAccess`: client-side wrappers. `MemberFactory` creates drivers from a ProgID and late-binds to them, so both COM and .NET drivers work. `AscomDriver` checks `InterfaceVersion` to decide which members (e.g. Platform 7 `Connect`/`DeviceState`) the driver really has and how to handle older ones.
- `ASCOM.Utilities`: Profile store (registry, `HKLM\SOFTWARE\ASCOM` in the **32-bit** view), Chooser, serial port, TraceLogger.
- `ASCOM.Astrometry`: managed wrappers over native SOFA and NOVAS C libraries, shipped for x86, x64 and ARM64.

**Alpaca Dynamic Clients** (`ASCOM.Utilities\AlpacaDynamicClients`): a COM local server that presents network Alpaca devices as ordinary COM drivers, plus its management app. It consumes published `ASCOM.*` NuGet packages from the ASCOMLibrary repo, not local source.

**Separate repositories:** `AscomLibrary\`, `AscomRemote\` and `OmniSimulators\`, when present, are nested clones of [ASCOMLibrary](https://github.com/ASCOMInitiative/ASCOMLibrary), [ASCOMRemote](https://github.com/ASCOMInitiative/ASCOMRemote) and [ASCOM.Alpaca.Simulators](https://github.com/ASCOMInitiative/ASCOM.Alpaca.Simulators). Changes there belong to those repos. The release build clones and bundles them itself.

**Installer:** InstallAware project `Installer\PlatformInstaller.mpr`/`.mia`. Newly shipped files must be added to it. Helper executables in `InstallerSupport\` are copied into `Installer\` by `installercopy.cmd` post-build. `InstallerSupport\Find GUIDs` (`MakeDynamicLists` configuration) scans source for GUIDs so `RemoveASCOM` can unregister them.

## Conventions

- **Published COM interfaces are frozen.** Add a new versioned interface (e.g. `ITelescopeV4` alongside `ITelescopeV3`) with a new GUID. A device interface change usually has to carry through to `DriverAccess` (wrapper, `DeviceState Classes`, version thresholds in `AscomDriver.cs`), the simulators, hubs, Dynamic Clients and driver templates.
- **Check the project file before editing a source file.** `ASCOM.DeviceInterface` was converted from VB and still contains old `.vb` twins that are not compiled; edit the `.cs` files. Other projects (several simulators, the `*.556` libraries) really are VB.
- **Core libraries must still compile for .NET Framework 3.5.** `Utilities`, `DriverAccess` and `Astrometry` target only 3.5; `DeviceInterface` and `Exceptions` multi-target 3.5, newer Framework and `netstandard2.0`.
- **Don't bump `AssemblyVersion`** on core libraries (6.0.0.0); existing drivers bind to it. Redirects from older versions are publisher policies in `InstallerSupport\RedirectionPolicies`.
- **Versions:** the Platform version is in `Installer\MasterPlatformVersion.txt`. The release build regenerates the shared `AssemblyVersionInfo.cs`/`.vb` (linked into projects) and rewrites the version in `Directory.Build.props` (NuGet packages). It also substitutes placeholders in the installer project (`ASCOMPlatformName`, `AscomPlatformInstaller`, `x.y.9999.9999`), so keep those intact.
- **Driver templates:** edit `DriverTemplates\VSIXInstaller\`. `DriverTemplates\TemplateSources\` is an old copy.
