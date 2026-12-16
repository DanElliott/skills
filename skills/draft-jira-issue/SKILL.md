---
name: draft-jira-issue
description: Draft a Jira issue (title, description, acceptance criteria) from a git branch's changes. Use when asked to write a Jira ticket, story, or issue for a branch.
---

# Draft Jira issue

Turn a branch's changes into a Jira draft written in Atlassian Wiki Markup.

## Steps

1. **Pin the range.** Base is the branch the user names, else the remote default branch. Compute `git merge-base <base> HEAD`. Done when you hold a merge-base SHA.
2. **Read the change.** Run `git log <merge-base>..HEAD` and `git diff <merge-base>...HEAD`. Open every changed file whose diff is not self-explanatory. Done when each changed file is accounted for in one behavior-level sentence.
3. **Find the why.** Take intent from commit messages, branch name, linked issue keys, and PR text. Done when you can state the problem solved in one sentence; if the diff holds no answer, ask the user.
4. **Draft.** Write the three parts below as a work item drafted before implementation: frame the background as the problem, changes as work to do, and criteria as outcomes to verify. Retain relevant technical constraints and migration notes, without referring to existing commits or presenting the work as completed. Done when every behavior from step 2 appears in the description or a criterion.
5. **Present** the draft inside one `text` code block so the markup stays raw, then name any assumptions.

## Draft parts

- **Title**: imperative, under 80 characters, names the outcome for the user or system, no issue key.
- **Description**: Atlassian Wiki Markup with these sections: `h2. Background` (the why), `h2. Proposed Changes` (bulleted behavior, not file lists), `h2. Notes` (migrations, config, risks; omit when empty).
- **Acceptance criteria**: `h2. Acceptance Criteria` as a `*` bullet list of observable, testable outcomes; each one verifiable by someone who never read the diff.

## Atlassian Wiki Markup

| Need | Markup |
|---|---|
| Heading | `h2. Text` |
| Bold / italic | `*bold*` / `_italic_` |
| Inline code | `{{code}}` |
| Code block | `{code:csharp}...{code}` |
| Bullets / numbers | `* item` / `# item` (nest with `**` / `##`) |
| Link | `[label\|https://url]` |
| Issue link | `PROJ-123` |
| Quote | `{quote}...{quote}` |
| Panel | `{panel:title=Note}...{panel}` |
| Table | `\|\|head\|\|head\|\|` then `\|cell\|cell\|` |

Use the Wiki Markup forms above for Jira fields that use the wiki renderer.
