# dotnet-tocpm

Dotnet global tool to convert solutions to the [Nuget CPM](https://devblogs.microsoft.com/nuget/introducing-central-package-management/).

## Summary

Switching to Nuget CPM can be a pain when it comes to bigger solutions containing a number of projects. `dotnet-tocpm` was created to perform this operation in one simple step.

## Requirements

The tool requires the .NET 10 runtime (or SDK) installed on the machine.

## Installation

Use the following command to install `dotnet-tocpm`:

```shell
dotnet tool install -g devdeer.tools.tocpm
```

After this command ran you can check the success by running:

```shell
tocpm -v
```

This should result in an output like this:

```shell
tocpm -v
1.0.1
```

## Usage

If you run the command without any params it will display the help information:

```shell
tocpm
USAGE:
    tocpm [OPTIONS] <COMMAND>

EXAMPLES:
    tocpm simulate .
    tocpm execute C:\temp\project
    tocpm execute C:\temp\project -f

OPTIONS:
    -h, --help       Prints help information
    -v, --version    Prints version information

COMMANDS:
    simulate    Simulates the operation at the provided location and writes the results to the console
    execute     Executes a real run at the specified location
```

A simple and secure way to test the tool is to perform a dry run. Use the `simulate` command for this by specifying a folder. Lets assume that you've got a solution in the folder `C:\temp\test`. Your command then would be

```shell
tocpm simulate C:\temp\test
```

The output would look something like this:

```shell
Running...
Found 17 files.
Found 31 unique packages.
┌───────────────────────────────────────────────────────────────────┬─────────┐
│ Package ID                                                        │ Version │
├───────────────────────────────────────────────────────────────────┼─────────┤
│ AspNetCore.HealthChecks.AzureStorage                              │ 6.1.2   │
│ NUnit3TestAdapter                                                 │ 4.3.1   │
│ StackExchange.Redis                                               │ 2.6.86  │
│ Swashbuckle.AspNetCore                                            │ 6.4.0   │
│ Swashbuckle.AspNetCore.Annotations                                │ 6.4.0   │
└───────────────────────────────────────────────────────────────────┴─────────┘
The following content would be written to D:\repos\Heurich\Laker\Directory.Packages.props if executed with command
execute:
<Project>
  <PropertyGroup>
    <ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>
  </PropertyGroup>
  <ItemGroup>
    <PackageVersion Include="AspNetCore.HealthChecks.AzureStorage" Version="6.1.2" />
    <PackageVersion Include="NUnit3TestAdapter" Version="4.3.1" />
    <PackageVersion Include="StackExchange.Redis" Version="2.6.86" />
    <PackageVersion Include="Swashbuckle.AspNetCore" Version="6.4.0" />
    <PackageVersion Include="Swashbuckle.AspNetCore.Annotations" Version="6.4.0" />
  </ItemGroup>
</Project>
```

To actually perform the operation you first replace `simulate` by `execute`. This also gives you 2 more options (run `tocpm execute -h`):

- `-f|--force` will prevent any confirmation from the user before executing the command.
- `-b|--backup` will create a copy of each project file in its folder with the file ending `.bak`.

## About DEVDEER

DEVDEER is a company from Magdeburg, Germany which is specialized in consulting, project management and development. We
are very focussed on Microsoft Azure as a platform to run our products and solutions in the cloud. So all of our backend
components usually runs in this environment and is developed using .NET. In the frontend area we are using react and a
huge bunch of packages to build our UIs.

You can find us online:

[![Website](https://img.shields.io/badge/Website-devdeer.com-304CF4?style=for-the-badge&logo=google-chrome&logoColor=white)](https://devdeer.com)

[![GitHub](https://img.shields.io/badge/GitHub-devdeer-1E2044?style=for-the-badge&logo=github)](https://github.com/devdeer)
![GitHub Org's stars](https://img.shields.io/github/stars/devdeer?style=for-the-badge&color=dfb043)

[![YouTube](https://img.shields.io/badge/YouTube-DEVDEER_STORIES-7CC3CD?style=for-the-badge&logo=youtube&logoColor=white&label=DEVDEER-STORIES)](https://m.youtube.com/@DEVDEER-STORIES)
[![YouTube](https://img.shields.io/badge/YouTube-Real_Coding_Freaks-7CC3CD?style=for-the-badge&logo=youtube&logoColor=white&label=codingfreaks)](https://m.youtube.com/@real-codingfreaks)


