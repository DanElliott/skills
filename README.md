# Dan Elliott's skills

A personally curated collection of portable agent skills. I may accept outside contributions selectively; this repository does not promise community maintenance.

## Skills

- [`draft-jira-issue`](skills/draft-jira-issue/SKILL.md): Draft a Jira issue from a branch's changes.
- [`google-dev-docs-style`](skills/google-dev-docs-style/SKILL.md): Write clear replies and documentation in Google developer documentation style.
- [`radzen-blazor`](skills/radzen-blazor/SKILL.md): Build and troubleshoot Blazor UI with Radzen.Blazor.
- [`vads-development`](skills/vads-development/SKILL.md): Build VADS interfaces, with ASP.NET Core-first guidance for setup, components, and form patterns.
- [`setup-dotnet-ci`](skills/setup-dotnet-ci/SKILL.md): Set up .NET GitHub CI with Cake, MinVer, Dependabot, and Release Drafter.

## Install

Use the [Skills CLI](https://github.com/vercel-labs/skills) to choose skills, agents, and installation scope interactively:

```bash
npx skills add DanElliott/skills
```

See the CLI's [installation guide](https://github.com/vercel-labs/skills#readme) for other options.

## Install manually

Copy a skill's entire directory, including `SKILL.md`, into the location for your agent:

- **GitHub Copilot:** `~/.copilot/skills/<skill-name>/` for personal use, or `.github/skills/<skill-name>/` in a project. See [GitHub's skill guide](https://docs.github.com/en/copilot/how-tos/copilot-cli/customize-copilot/add-skills).
- **Claude Code:** `~/.claude/skills/<skill-name>/` for personal use, or `.claude/skills/<skill-name>/` in a project. See [Claude Code's skills guide](https://code.claude.com/docs/en/skills).
- **Codex:** `~/.agents/skills/<skill-name>/` for personal use, or `.agents/skills/<skill-name>/` in a project. See [Codex's skills guide](https://developers.openai.com/codex/skills); check it for current installation details.

The skills use the portable `SKILL.md` format. Some frontmatter fields, such as Claude Code's invocation controls, may only affect agents that support them.

## License

These skills are released under the [MIT License](LICENSE).
