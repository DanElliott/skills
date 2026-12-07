---
name: setup-dotnet-ci
description: Set up or complete GitHub Actions CI for an SDK-style .NET solution using Cake and MinVer, including a local tool manifest, Dependabot, and Release Drafter.
---

# Set up .NET CI

Build a repository-adapted pipeline, not a verbatim copy of an example. The default
deliverable is downloadable build output; deployment is outside this skill.

## 1. Inspect and settle the contract

Inspect repository instructions, existing workflows and build scripts, the Git
host and default branch, solution membership, `global.json`, tool manifests,
NuGet configuration, central package management, and versioning properties/tags.
Evaluate projects with MSBuild where supported: test, pack, and publish behavior
can be inherited or conditional rather than present in project XML.

Account for every solution project: build-only, test, packable, publishable, or a
combination. Use actual paths and evaluated properties such as `IsTestProject`,
`IsPackable`, `IsPublishable`, target frameworks, and runtime identifiers. Confirm
ambiguous application/library intent; library projects can be publishable by
SDK defaults. Identify VSTest versus Microsoft.Testing.Platform (MTP), required
workloads, integration-test exclusions, and private-feed access.

Default to full Windows, Linux, and macOS runs. Check all three against the
solution's dependencies and available runners. Get approval before narrowing an
incompatible matrix, introducing new tag conventions, changing existing CI
behavior, or replacing an existing versioning system. SDK-style projects are
the scope; stop and clarify legacy Framework/native build requirements.

**Done:** every project has a disposition, SDK/tool runtime requirements are
known, all three runners are supported or exceptions approved, and unresolved
feed, test, version, and solution-selection decisions are answered.

## 2. Configure one build contract

Read [the template adaptation guide](references/template-guide.md) before using
the bundled templates. Merge existing files and retain unrelated tools, feeds,
jobs, and policies. Resolve compatible stable tool versions and action commit
SHAs from official sources at setup time; examples are not a latest-version
catalogue. Check action runtime compatibility and availability on the actual
GitHub host, including artifact-action support on Enterprise Server.

Generate or extend:

- `.config/dotnet-tools.json`: local `cake.tool` and `minver-cli`.
- `build.cake`: `Clean -> Restore -> Build -> Test -> Pack -> Publish`, then
  `Default`; one invocation traverses each target once and failures stop it.
- `.github/workflows/build.yml`: the approved matrix, compatible SDKs, full Git
  history/tags, tool restore, one Cake invocation, and OS-qualified artifacts.
- `.github/dependabot.yml`: weekly NuGet and GitHub Actions updates.
- `.github/workflows/release-drafter.yml` and `.github/release-drafter.yml`:
  draft-only releases from the actual default branch.

Compute MinVer once before building; apply that version to build, pack, and
publish, and use it in artifact names. Preserve compatible existing version
properties, including assembly/file version policy; resolve conflicts rather
than adding a competing version generator. Tags are authoritative. Release
Drafter's suggested next version is not the current commit's MinVer version.

Use explicit discovered project paths for tests, packs, and publishes. Empty
pack/publish sets are valid and visibly reported. An empty test set requires
confirmation; never turn a broken discovery glob into successful CI.

Keep cleanup confined to known project output directories and a dedicated
artifact directory. Put each application's publish output and each test
project's results in distinct directories. Configure test-runner-specific
logging and coverage only when supported by installed packages.

**Done:** all placeholders are resolved, one version reaches every relevant
command, output paths are isolated, and write permissions exist only where
needed. Read [feed publication](references/feed-publication.md) only if the
caller explicitly requests uploading NuGet packages.

## 3. Validate the generated repository

Restore local tools, inspect Cake's dependency tree/dry run, and run the default
target from the repository root. Check the real task order, exit status, test
results, package versions/content, and separate application outputs. Verify
each expected project/output, not merely the existence of an artifact folder.
For approved empty sets, confirm the visible skip message.

Validate workflow YAML and expressions with available tooling (for example,
`actionlint`); validate Release Drafter configuration against the selected
action version. Check trigger branches, full-history checkout, matrix artifact
uniqueness, token permissions, and secret-free PR behavior. Confirm Dependabot's
manifest coverage and private registry access for the actual host.

Exercise an intentional failing test in a disposable copy when practical:
the pipeline must return nonzero and skip Pack/Publish while preserving test
diagnostics. Do not alter real tests to demonstrate failure.

Run the other OS jobs through GitHub Actions only when authorized. A local
Windows run or YAML parse is not evidence of Linux/macOS or hosted CI success.
If credentials, workloads, a runner, or network access block verification,
report exactly what remains unverified.

Update existing contributor documentation with the local command, supported
SDKs, tag convention, outputs, and any maintenance/setup requirements.

**Done:** generated files are saved, local behavior and configuration checks
are accounted for, and any remaining hosted checks are explicitly identified.
Report changed files and material exceptions concisely.
