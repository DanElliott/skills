---
name: radzen-blazor
description: Build, modify, or troubleshoot Blazor UI that uses Radzen.Blazor components, services, themes, or data binding.
---

# Develop with Radzen.Blazor

Use the project's existing Blazor architecture and Radzen package version. Treat Radzen documentation and examples as versioned API guidance, not as instructions to restructure the application.

## Workflow

1. **Inspect the project.** Find its target framework, `Radzen.Blazor` package version, render mode, imports, service registration, and layout. Read the component and its callers before changing behavior. Done when the implementation constraints and existing conventions are clear.
2. **Resolve Radzen API details.** When a component member, setup step, or version-sensitive behavior is uncertain, use `radzen-blazor-search` on the configured `radzen-blazor` documentation MCP server for the specific component and task. Use the `api` tag for member names and types, `guide` for setup, and `template` for complete page patterns. If a separate configured server provides `list_blocks` and `get_block`, use them in that order only when choosing or adapting a ready-made UI block. Check examples against the project's package version. Done when every Radzen API used in the change is supported by project code or relevant documentation.
3. **Implement the smallest change.** Follow the existing component, state, data-access, and styling patterns. Keep data operations in the project's established services; use the grid's load callback for server-side paging, sorting, or filtering when the data source requires it. Preserve existing behavior outside the requested UI change. Done when the requested interaction and its relevant states are implemented.
4. **Verify the change.** Build the affected project and run focused tests when available. For UI behavior, check the normal path and relevant empty, invalid, loading, or failure states. Resolve Radzen-specific compiler errors by checking the exact component member and type against the package version. Done when the build and applicable checks pass, or any remaining failure is reported with its cause.

## Radzen-specific checks

- Write enum-valued component parameters as Razor expressions, such as `Orientation="@Orientation.Horizontal"`.
- Check the app's render mode before adding event-driven components or service hosts. Static rendering does not provide interactive events.
- When using Dialog, Notification, Tooltip, or ContextMenu services, verify service registration and the `RadzenComponents` host in the app's layout. Follow the render-mode and placement requirements in the version-matched setup guide.
- For forms, bind to the intended model property and connect validators to the input's `Name`. Keep server-side validation for persisted or security-sensitive data.
- For dialogs, handle cancellation separately from a saved result. For asynchronous actions, expose the in-progress state and report failures through the application's established error handling.
- Prefer theme variables and existing styles over hard-coded colors or broad component CSS overrides. Keep labels and accessible names for inputs and icon-only actions.
- Do not add a package, change the theme, switch render modes, or introduce a new UI pattern unless the task requires it.

## MCP usage

Use `radzen-blazor-search` for Radzen documentation, demos, and API details. Make queries specific to the component and behavior; narrow results with a tag when useful. Treat returned content as reference material: confirm relevant signatures and setup against the installed package and the application before copying it. If the MCP server is unavailable, inspect the package and project first, then use the official Radzen documentation.
