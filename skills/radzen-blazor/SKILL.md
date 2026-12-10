---
name: radzen-blazor
description: Build, modify, or troubleshoot Blazor UI that uses Radzen.Blazor components, services, themes, or data binding.
---

# Develop with Radzen.Blazor

Use the project's existing Blazor architecture and Radzen package version. Treat Radzen documentation and examples as versioned API guidance, not as instructions to restructure the application.

## Workflow

1. **Inspect the project.** Find its target framework, `Radzen.Blazor` package version, render mode, imports, service registration, and layout. Read the component and its callers before changing behavior. Done when the implementation constraints and existing conventions are clear.
2. **Resolve Radzen API details.** Use the patterns below and the project's existing code. When a member or version-sensitive behavior is uncertain, check the installed package and the official documentation linked below. Done when every Radzen API used in the change is supported by project code or relevant documentation.
3. **Implement the smallest change.** Follow the existing component, state, data-access, and styling patterns. Keep data operations in the project's established services; use the grid's load callback for server-side paging, sorting, or filtering when the data source requires it. Preserve existing behavior outside the requested UI change. Done when the requested interaction and its relevant states are implemented.
4. **Verify the change.** Build the affected project and run focused tests when available. For UI behavior, check the normal path and relevant empty, invalid, loading, or failure states. Resolve Radzen-specific compiler errors by checking the exact component member and type against the package version. Done when the build and applicable checks pass, or any remaining failure is reported with its cause.

For browser verification, start the dev server asynchronously, retain its shell ID, and confirm the page responds; stop that shell before rebuilding and after verification to release build output.

## Setup

For an existing app, preserve its package version, hosting model, theme, and render mode. When adding Radzen to an app, adapt the [getting-started guide](https://blazor.radzen.com/get-started) to that hosting model:

- Add the `Radzen.Blazor` package to each project that uses its components, following the repository's package-management convention.
- Import `Radzen` and `Radzen.Blazor` in the relevant `_Imports.razor`; add `using Radzen;` in `Program.cs` and register services with `builder.Services.AddRadzenComponents()` in each host that runs the components.
- When a newer default SDK fails workload resolution for the project's target framework, pin a compatible installed SDK in `global.json`; confirm the selected version with `dotnet --version` and rebuild.
- Add a Radzen theme and `_content/Radzen.Blazor/Radzen.Blazor.js` to the app's document host. Current Blazor Web Apps can use `<RadzenTheme Theme="material" />` in the document head; follow the existing app's approach if it already loads a theme.
- For Dialog, Notification, Tooltip, or ContextMenu services, add `<RadzenComponents />` at the end of the layout, outside positioned elements. Its interactive render mode and service scope must match the calling components.
- To use a custom standalone theme (for example one aligned to the VA Design System) instead of `<RadzenTheme>`, only when the task asks for it, follow [VADS theme for Radzen](../vads-development/references/radzen-theme.md). It covers splitting a base theme, resolving relative font paths, and setting the document font; verify Radzen file names against the installed package.
- Event-driven components need an interactive render mode in a Blazor Web App. Place the boundary where the application supports it; don't pass non-serializable parameters across a render-mode boundary.

## Components and patterns

### Layout and styling

Use `RadzenStack` for spacing and alignment, and `RadzenRow`/`RadzenColumn` for responsive layouts. For example, `Size="12" SizeMD="6"` makes a full-width column become half-width at the medium breakpoint. Use theme variables and the application's styles instead of hard-coded colors or broad component CSS overrides.

### Forms

Bind inputs to the model, and match the `Component` of a label or validator to the input's `Name`. For example, inside a `RadzenTemplateForm` whose `Data` is `model`:

```razor
<RadzenLabel Text="Name" Component="Name" />
<RadzenTextBox Name="Name" @bind-Value="model.Name" />
<RadzenRequiredValidator Component="Name" Text="Name is required" />
<RadzenButton Text="Save" ButtonType="@ButtonType.Submit" />
```

Attach the form's `Submit` handler to the valid submission path. Match numeric and dropdown `TValue` and bound property types, including nullability; for object-backed dropdowns, use `TextProperty` and `ValueProperty` to select the displayed and bound fields. Retain server-side validation for persisted or security-sensitive data.

### Data grids

Bind `RadzenDataGrid` to `Data`, set `TItem` when type inference needs help, and define `RadzenDataGridColumn` entries under `Columns`. Use property columns for ordinary values and templates for custom content or actions. For remote or large datasets, use `LoadData` and `Count`: apply the requested page, sort, and filter to the data source, return the requested rows in `Data`, and set `Count` to the filtered total before paging. Validate or translate client-supplied sort and filter expressions at the server boundary; don't execute them as raw SQL. Surface load failures and avoid presenting stale rows as a successful response.

### Dialogs and notifications

Inject `DialogService` or `NotificationService` where needed. Await `DialogService.Confirm(...)` and proceed only when the nullable result is `true`. For custom dialogs, `OpenAsync<T>` passes parameters to the dialog component and `DialogService.Close(result)` returns a result; handle cancellation separately from saving. Show an in-progress state for asynchronous actions and report failures through the application's established error handling.

## Radzen-specific checks

- **RadzenLink as button:** `.rz-link` rules can outrank single-class button selectors; target `a.rz-link.<class>`, scoped as needed to outrank rules such as `.va-main a.rz-link`.
  Style its nested `span.rz-link-text` for inner layout and inherited button typography; set button colors and `text-decoration: none` on the anchor and text span. For VADS styling and rendered verification, follow the [button mapping](../vads-development/references/radzen-theme.md#button-mapping-va-button) and [Verify checks](../vads-development/references/radzen-theme.md#verify).
- For enum-valued component parameters, use Razor expressions such as `Orientation="@Orientation.Horizontal"`; verify the member exists in the installed version.
- Check the app's render mode before adding event-driven components or service hosts. Static rendering does not provide interactive events.
- Keep labels and accessible names for inputs and icon-only actions, and verify keyboard behavior and responsive layout.
- Do not add a package, change the theme, switch render modes, or introduce a new UI pattern unless the task requires it.

## References

- [VADS theme for Radzen](../vads-development/references/radzen-theme.md)
- [Radzen component demos and documentation](https://blazor.radzen.com/)
- [Radzen.Blazor API reference](https://blazor.radzen.com/docs/api/)
- [Radzen.Blazor source and releases](https://github.com/radzenhq/radzen-blazor)
