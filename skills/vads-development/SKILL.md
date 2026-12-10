---
name: vads-development
description: Build, set up, and troubleshoot interfaces with the VA Design System (VADS), especially in ASP.NET Core MVC, Razor Pages, and Blazor; also covers React forms, vanilla web components, common patterns, tokens, and utilities.
---

# Develop with the VA Design System

Use this skill when a task involves VADS components, styles, form patterns, or setup. Treat VADS as a set of versioned web components, styles, and design guidance. The skill's guidance works without VADS-specific MCP tools; use the project's installed packages and official public documentation when details are version-sensitive.

## Workflow

1. **Inspect the project.** Identify its framework, target runtime, rendering model, VADS package versions, asset pipeline, and existing design conventions. Distinguish MVC/Razor Pages from Blazor, and production React forms from vanilla prototypes. Done when the relevant rendering, package, and styling constraints are clear.
2. **Choose the matching integration.** Read `references/aspnet-core.md` for ASP.NET Core, `references/radzen-theme.md` for a VADS-aligned standalone theme for Radzen.Blazor components, `references/react-and-prototypes.md` for React or vanilla web components, and `references/forms-and-accessibility.md` for form flows or accessibility. Load only the references that match the task. Done when each proposed API and pattern is appropriate for the project's stack.
3. **Verify VADS details.** Check the installed package and the official component or pattern documentation for exact attributes, events, slots, maturity, and version-specific behavior. Use HTML attribute names in markup; use JavaScript properties when an API requires an object or array. Done when every VADS API in the change is supported by the installed version or an authoritative reference.
4. **Implement the smallest change.** Preserve the application's hosting model and frontend pipeline. Prefer VADS components, tokens, and utilities over custom lookalikes. Adapt design concepts across stacks, but keep framework-specific code in its own integration. Done when the requested behavior works without changing unrelated UI or application architecture.
5. **Verify the result.** Build the affected project and run focused tests. For local browser checks, start the dev server asynchronously, retain its shell ID, and confirm the page responds; stop that shell before rebuilding and after verification. Check the relevant interaction, validation and error states, keyboard behavior, and responsive layout. Done when applicable checks pass, or remaining failures and unverified behavior are reported plainly.

For Radzen themes, complete the [screenshots, computed-style comparison, font readiness, and browser fallbacks](references/radzen-theme.md#verify).

## Shared guidance

- Use the VADS CSS library and web-component packages already chosen by the project. Follow its package manager, asset bundler, and deployment conventions rather than adding a second loading path.
- VADS custom elements use `va-*` tags. In HTML, attributes are generally kebab-case; JavaScript property names are generally camelCase. Confirm exact names in the installed component API.
- Custom events are not interchangeable with framework-native input events. Check the event name and payload for the component, then wire it through the host framework's supported event mechanism.
- Use VADS design tokens and utility classes for styling. Check the official token or utility reference for exact names instead of guessing or hard-coding values.
- Component accessibility does not replace page-level accessibility. Keep meaningful headings, visible labels, validation feedback, logical focus, and keyboard-operable controls.
- VADS guidance for the VA.gov page shell is specific to VA.gov experiences. Apply it only when the project needs that shell; do not add VA branding or page structure to unrelated applications.
- Production `uiSchema` and JSON Schema form patterns are React/vets-website integration guidance. For MVC, Razor Pages, Blazor, or vanilla HTML, adapt the user-flow and field-design concepts; do not present React code as portable.

## References

- [VA Design System components](https://design.va.gov/components/)
- [VA Design System patterns](https://design.va.gov/patterns/)
- [VADS installation guidance](https://design.va.gov/about/developers/install)
- [Using VADS web components](https://design.va.gov/about/developers/using-web-components)
- [VADS accessibility guidance](https://design.va.gov/accessibility/)
- [Blazor JavaScript interoperability](https://learn.microsoft.com/aspnet/core/blazor/javascript-interoperability/)
