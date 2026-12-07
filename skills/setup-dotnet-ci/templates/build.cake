var target = Argument("target", "Default");
var configuration = Argument("configuration", "Release");
FilePath solution = File("__SOLUTION_PATH__");
var projects = new FilePath[] { File("__PROJECT_PATH__") };
var testProjects = new FilePath[] { File("__TEST_PROJECT_PATH__") };
var packProjects = new FilePath[] { File("__PACK_PROJECT_PATH__") };
var publishProjects = new FilePath[] { File("__PUBLISH_PROJECT_PATH__") };
DirectoryPath artifacts = Directory("./Artifacts");
var version = "";
var minVerTagPrefix = "__TAG_PREFIX__";

Func<DotNetMSBuildSettings> versionSettings = () =>
    new DotNetMSBuildSettings()
        .WithProperty("Version", version)
        .WithProperty("PackageVersion", version.Split('+')[0])
        .WithProperty("InformationalVersion", version)
        .WithProperty("MinVerSkip", "true")
        .WithProperty("GeneratePackageOnBuild", "false")
        .WithProperty("ContinuousIntegrationBuild",
            BuildSystem.IsLocalBuild ? "false" : "true");

Task("Clean")
    .Does(() =>
    {
        CleanDirectory(artifacts);
        foreach (var project in projects)
        {
            var directory = project.GetDirectory();
            foreach (var name in new[] { "bin", "obj" })
            {
                var output = directory.Combine(Directory(name));
                if (DirectoryExists(output))
                    DeleteDirectory(output,
                        new DeleteDirectorySettings { Recursive = true, Force = true });
            }
        }
    });

Task("Restore")
    .IsDependentOn("Clean")
    .Does(() =>
    {
        IEnumerable<string> output;
        var arguments = new ProcessArgumentBuilder().Append("minver");
        arguments.Append("--tag-prefix").AppendQuoted(minVerTagPrefix);
        var exitCode = StartProcess("dotnet", new ProcessSettings
        {
            Arguments = arguments,
            RedirectStandardOutput = true
        }, out output);
        if (exitCode != 0)
            throw new Exception("MinVer failed with exit code " + exitCode);
        version = string.Join("\n", output).Trim();
        if (!System.Text.RegularExpressions.Regex.IsMatch(version,
            @"^\d+\.\d+\.\d+(?:-[0-9A-Za-z.-]+)?(?:\+[0-9A-Za-z.-]+)?$"))
            throw new Exception("MinVer did not return a single semantic version.");
        Information("Version: {0}", version);
        System.IO.File.WriteAllText(
            artifacts.CombineWithFilePath("version.txt").FullPath, version);
        DotNetRestore(solution.FullPath, new DotNetRestoreSettings
        {
            MSBuildSettings = new DotNetMSBuildSettings()
                .WithProperty("Configuration", configuration)
        });
    });

Task("Build")
    .IsDependentOn("Restore")
    .Does(() => DotNetBuild(solution.FullPath, new DotNetBuildSettings
    {
        Configuration = configuration,
        NoRestore = true,
        MSBuildSettings = versionSettings()
    }));

Task("Test")
    .IsDependentOn("Build")
    .Does(() =>
    {
        if (testProjects.Length == 0)
            Information("No test projects (confirmed during setup).");
        for (var i = 0; i < testProjects.Length; i++)
        {
            DotNetTest(testProjects[i].FullPath, new DotNetTestSettings
            {
                Configuration = configuration,
                NoBuild = true,
                NoRestore = true,
                Loggers = new[] { "trx" },
                ResultsDirectory = artifacts.Combine(Directory("Tests/" + i)),
                MSBuildSettings = versionSettings()
            });
            var resultsDirectory = artifacts.Combine(Directory("Tests/" + i));
            if (!DirectoryExists(resultsDirectory)
                || GetFiles(resultsDirectory.FullPath + "/**/*.trx").Count() == 0)
                throw new Exception(
                    "Test project produced no TRX result: " + testProjects[i].FullPath);
        }
    });

Task("Pack")
    .IsDependentOn("Test")
    .Does(() =>
    {
        if (packProjects.Length == 0)
            Information("No packable projects.");
        for (var i = 0; i < packProjects.Length; i++)
        {
            var project = packProjects[i];
            var outputDirectory = artifacts.Combine(Directory("Packages/" + i));
            DotNetPack(project.FullPath, new DotNetPackSettings
            {
                Configuration = configuration,
                NoBuild = true,
                NoRestore = true,
                OutputDirectory = outputDirectory,
                MSBuildSettings = versionSettings()
            });
            if (!DirectoryExists(outputDirectory)
                || GetFiles(outputDirectory.FullPath + "/**/*.nupkg").Count() == 0)
                throw new Exception(
                    "Packable project produced no package: " + project.FullPath);
        }
    });

Task("Publish")
    .IsDependentOn("Pack")
    .Does(() =>
    {
        if (publishProjects.Length == 0)
            Information("No publishable applications.");
        for (var i = 0; i < publishProjects.Length; i++)
        {
            DotNetPublish(publishProjects[i].FullPath, new DotNetPublishSettings
            {
                Configuration = configuration,
                NoBuild = true,
                NoRestore = true,
                OutputDirectory = artifacts.Combine(Directory("Publish/" + i)),
                MSBuildSettings = versionSettings()
            });
            var outputDirectory = artifacts.Combine(Directory("Publish/" + i));
            if (!DirectoryExists(outputDirectory)
                || GetFiles(outputDirectory.FullPath + "/**/*").Count() == 0)
                throw new Exception(
                    "Publishable project produced no output: " + publishProjects[i].FullPath);
        }
    });

Task("Default").IsDependentOn("Publish");
RunTarget(target);
