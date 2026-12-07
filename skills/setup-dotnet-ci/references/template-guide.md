# Template adaptation

Templates are in `../templates/`. Copy them to their intended destination only
after inspection. Replace every `__TOKEN__`; preserve native `${{ ... }}` GitHub
expressions and Release Drafter's `$CHANGES`/`$RESOLVED_VERSION` variables.

| Template | Destination | Required adaptation |
| --- | --- | --- |
| `dotnet-tools.json` | `.config/dotnet-tools.json` | Resolve compatible exact tool versions; merge unrelated tools. |
| `build.cake` | `build.cake` | Solution and classified project paths; test-runner settings; version policy and `__TAG_PREFIX__` tag prefix. |
| `build.yml` | `.github/workflows/build.yml` | Branch, SDK versions, action SHAs, supported runners. |
| `dependabot.yml` | `.github/dependabot.yml` | Manifest directories and private registries. |
| `release-drafter-workflow.yml` | `.github/workflows/release-drafter.yml` | Branch, action SHA and host-specific settings. |
| `release-drafter-config.yml` | `.github/release-drafter.yml` | Tag prefix and existing release-note conventions. |

## Tools and SDKs

Use `dotnet new tool-manifest` only when no root manifest exists, then
`dotnet tool install cake.tool --version <exact-version>` and
`dotnet tool install minver-cli --version <exact-version>`; use `update` for
existing entries. Commit the manifest and restore it with `dotnet tool restore`.

The example pins Cake.Tool 7.0.0 and minver-cli 8.0.0, verified on 2026-12-07.
These require a .NET 10-compatible runtime; check the selected versions rather
than assuming that a solution's SDK can run its tools. Install the tool runtime
alongside the solution SDK when necessary; preserve `global.json` selection and
roll-forward policy. Pin approved SDKs consistently for all matrix runners.

## Cake and versioning

The example is for framework-dependent, portable projects using VSTest. Populate
its arrays from the evaluated solution inventory, not from folder naming. Use
empty arrays for confirmed absent categories. The template derives per-project
directories from zero-based array indexes (`Artifacts/Tests/<index>`,
`Artifacts/Packages/<index>`, and `Artifacts/Publish/<index>`), not project
keys. Keep each array in inventory order; inserting or reordering entries changes
which project an index identifies and can change its output path. Consumers of
these outputs must adapt to the same inventory and ordering. These directories
are isolated, not a stable naming contract. Clean known `bin`/`obj` directories
only after accounting for custom output paths, shared directories, and files
that are not generated.

Configure MinVer's tag prefix and pre-release options. Name the convention
from an existing CLI/environment setting or a confirmed repository convention;
do not treat an MSBuild-only `MinVerTagPrefix` property as an input to
`minver-cli`. Replace `__TAG_PREFIX__` with the exact CLI prefix inside the
surrounding quotes in the C# template, such as `"v"` for `v1.2.3` tags or `""`
after confirming the repository uses no prefix. Confirm missing conventions
before choosing them. The Cake example always passes `--tag-prefix` explicitly,
including an empty confirmed prefix, so an ambient `MINVERTAGPREFIX` cannot
override the convention. The CLI validates the prefix while Cake captures stdout
once, checks its exit code, and passes the result explicitly through MSBuild.
Its `MinVerSkip` property avoids recalculating the version when the MinVer
MSBuild package is also installed. Adapt this to an existing compatible policy
rather than changing assembly versioning silently.

Disable `GeneratePackageOnBuild` for this pipeline so automatic packing cannot
precede the test gate. Inspect custom build targets for equivalent early
packaging/publication side effects and resolve them before enabling CI.

For MTP, consult the installed SDK/framework runner's documentation and adapt
Cake arguments/logging; VSTest's `--logger trx` and collectors are not universal.
Adapt the per-project result check to the same runner's report format.
For multi-target tests, preserve per-framework results instead of fixed log
filenames. Add coverage collectors only when the required package is present.
Runtime-specific/self-contained publishing needs matching restore/build inputs
and isolated RID/framework outputs; `NoBuild` works only for outputs already
built with those inputs. Keep these changes within the same task chain.

Cake dependencies make `--target=Test` build its prerequisites. Use
`--exclusive --target=Test` only when prerequisites intentionally already exist;
the workflow runs `Default` once, not several dependency-bearing targets.

## Workflow and host compatibility

Resolve each `__*_REF__` to a reviewed full action commit SHA and annotate its
release version. Choose versions whose action runtime is supported by the host
and runner. GitHub Enterprise Cloud and Server have different capabilities:
verify artifact-action compatibility for the server version; adapt upload/
download actions together. Private organizations may require mirrored actions
or self-hosted runners. Resolve these before declaring the matrix viable.

The build template uses PowerShell Core on every runner, read-only token
permissions, full checkout history, and no feed/deployment writes. Successful
outputs and diagnostic uploads are separate; failed tests still fail the job.
Missing artifact files on a successful build are errors.
The generated Cake pipeline must check each classified test, pack, and publish
project for its expected per-project output. Keep confirmed empty arrays
empty and report them without output checks; do not let `Artifacts/version.txt`
or any other aggregate file mask a missing project output. Package and publish
outputs remain nested beneath `Artifacts/Packages/<index>/` and
`Artifacts/Publish/<index>/`; artifact consumers must follow the generated
inventory order because these index-based paths are not stable project keys.

Private feeds require both CI and Dependabot authentication. Prefer existing
credential providers or environment-backed NuGet credentials; keep plaintext
tokens out of committed configuration and artifacts. Fork PRs generally lack
private secrets; settle the intended behavior explicitly instead of making
restore failures look successful.

## Dependabot

Discover manifest locations, including nested solutions and
`Directory.Packages.props`; add appropriate NuGet update entries without
overlapping directories. GitHub Actions updates conventionally use `/`.
Preserve existing schedules/groups and add weekly entries where absent.

Check local-tool manifest coverage against the actual Dependabot implementation
and host version. A NuGet update entry alone is not proof that
`.config/dotnet-tools.json` is maintained. If unsupported or unverified, document
the gap and the explicit `dotnet tool update ... --version ...` maintenance
procedure; offer alternative automation only if requested.

Private registries belong in Dependabot's `registries` configuration with
Dependabot secrets, which are separate from Actions secrets. Server-side
Dependabot enablement and secret creation may require a human administrator.

## Release Drafter

The minimal configuration uses only draft name/tag and body templates, avoiding
version-specific category schemas. Extend categories and label-based version
suggestions using documentation for the selected action version.

Run only on default-branch pushes/manual dispatch, with `contents: write` and
`pull-requests: read`. Keep `publish: false`; validate its availability for the
selected action. No checkout of PR code or `pull_request_target` is needed.
Configure Enterprise API/host support using that action version's instructions
(some versions use `GHE_HOST`); avoid adding an obsolete variable universally.
The config must be available on the branch from which the action loads it.

Before a human publishes a draft, align its proposed tag/version with the
intended commit and tag-first MinVer convention. A published-release build
checks out that tag; drafting never creates tags or publishes releases.

## Primary references

- [Cake .NET tool](https://cakebuild.net/docs/running-builds/runners/dotnet-tool)
- [Cake .NET aliases](https://cakebuild.net/api/Cake.Common.Tools.DotNet/)
- [MinVer usage and CLI options](https://github.com/adamralph/minver#readme)
- [.NET local tools](https://learn.microsoft.com/dotnet/core/tools/local-tools-how-to-use)
- [Dependabot ecosystems](https://docs.github.com/en/code-security/reference/supply-chain-security/supported-ecosystems-and-repositories)
- [Dependabot configuration](https://docs.github.com/en/code-security/reference/supply-chain-security/dependabot-options-reference)
- [Release Drafter](https://github.com/release-drafter/release-drafter#readme)
- [Artifact action Enterprise support](https://github.com/actions/upload-artifact#readme)
