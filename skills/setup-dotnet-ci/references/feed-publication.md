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
