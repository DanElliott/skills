# Opt-in NuGet feed uploads

Reach this branch only when the caller explicitly requests package-feed uploads.
Confirm the feed URL/host, package selection, authentication method, event policy,
and one publishing runner (Ubuntu when compatible, otherwise an approved OS).

Add a separate job depending on the entire successful build matrix. Download
only the designated runner's package artifact; use the matching artifact-action
generation and exact artifact name, not a wildcard across OS builds.
The template exposes `needs.build.outputs.version`; select, for example,
`build-ubuntu-latest-${{ needs.build.outputs.version }}` after approving Ubuntu
as the publishing runner. All matrix legs must compute the same version from
the same commit and options; never add OS-specific version metadata.

Allow writes only on trusted default-branch pushes or published releases:

```yaml
if: >-
  (github.event_name == 'push' &&
   github.ref == 'refs/heads/__DEFAULT_BRANCH__') ||
  github.event_name == 'release'
```

The build workflow's release trigger must be `types: [published]`. For manual
publication, add a separately approved policy instead of treating every manual
build as trusted publication. PRs, including Dependabot and same-repository
PRs, never upload packages to a feed.

Place the release comparison after artifact download and before every feed push.
Pass the event tag through the environment rather than interpolating it into
the PowerShell script. Remove the established tag prefix, then normalize both
versions exactly like `build.cake` (`Split('+')[0]`) to exclude build metadata.
Compare the remaining versions case-sensitively; a mismatch fails publication:

```yaml
- name: Verify published release tag
  if: ${{ github.event_name == 'release' }}
  shell: pwsh
  env:
    RELEASE_TAG: ${{ github.event.release.tag_name }}
    TAG_PREFIX: "__TAG_PREFIX__"
    COMPUTED_VERSION: ${{ needs.build.outputs.version }}
  run: |
    $tag = $env:RELEASE_TAG
    $prefix = $env:TAG_PREFIX

    if ([string]::IsNullOrWhiteSpace($tag)) {
      throw "The published release has no tag name."
    }
    if ($prefix.Length -gt 0 -and
        -not $tag.StartsWith($prefix, [System.StringComparison]::OrdinalIgnoreCase)) {
      throw "Release tag '$tag' does not use the configured prefix '$prefix'."
    }

    $releaseVersion = ($tag.Substring($prefix.Length) -split '\+', 2)[0]
    $packageVersion = ($env:COMPUTED_VERSION -split '\+', 2)[0]

    if ($releaseVersion.Length -eq 0) {
      throw "Release tag '$tag' has no version after its prefix."
    }
    if ($packageVersion -cne $releaseVersion) {
      throw "Package version '$packageVersion' does not match release tag version '$releaseVersion'."
    }
```

The prefix placeholder is an established tag prefix such as `v`, or an empty
string in a project that has no prefix. Replace it once; do not infer a prefix
from the release name. The published-release guard is the only branch that
executes the check, so default-branch prerelease packages follow the unchanged
default-branch path. Verification failures leave the feed untouched.

Give `packages: write` only to a GitHub Packages upload job; other feeds need
their own narrowly scoped secret or identity. Derive the correct feed endpoint
from the actual host; GitHub.com examples are not Enterprise endpoints.
Provision credentials without committing them. Configure Dependabot credentials
separately if these packages are consumed.

Push selected `.nupkg` files; publish `.snupkg` only to a compatible symbol feed.
Avoid nested artifact paths accidentally hiding packages. Confirm whether
duplicate versions should fail or intentionally use `--skip-duplicate`.
For an approved no-package solution, omit this job and report why.

Default-branch packages may be MinVer prereleases; published-release packages
must match the selected release tag. Keep draft release version proposals
separate from package versions.

Validate the event guard for PR/default-branch/release/manual events, the
single-runner artifact selection, and download paths before enabling writes.
Do not push packages merely to validate configuration without authorization.
