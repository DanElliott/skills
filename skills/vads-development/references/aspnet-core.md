# VADS in ASP.NET Core

Use this reference for ASP.NET Core MVC, Razor Pages, or Blazor. These hosts can render VADS custom elements, but their client-side event and lifecycle integration differs. Inspect the application before choosing an approach.

## MVC and Razor Pages

1. Install `@department-of-veterans-affairs/web-components` and `@department-of-veterans-affairs/css-library` through the repository's existing frontend package and asset pipeline. Serve the built assets through the application's established static-file or bundler setup. Check the current VADS installation guide for version-specific import paths.
2. Load the web-component loader once in the shared layout or the relevant page bundle. Load the CSS library and utilities using the same asset pipeline.
3. Render `va-*` elements in Razor markup as HTML custom elements. Use documented kebab-case HTML attributes for primitive values. Set object or array properties through JavaScript when the component API requires them.
4. For VADS custom events, attach a JavaScript event listener after the element exists. Read the component's documented `CustomEvent.detail`, then call an application endpoint or update page state using the app's established pattern.
5. Preserve ASP.NET Core model binding, antiforgery protection, and server-side validation. A component's client-side validation or event does not replace server validation.

For example, the element itself is ordinary Razor markup; its behavior comes from the registered VADS custom element:

```html
<va-text-input label="Email address" name="email" type="email" required></va-text-input>
```

## Blazor

1. Identify the app model and render mode. Static server rendering, Interactive Server, and WebAssembly have different points at which JavaScript can run.
2. Load VADS scripts and styles in the app's existing host. Register custom elements once; avoid re-registering them on every component render.
3. Render VADS tags in Razor markup and use HTML attributes for primitive values. For custom VADS events or non-primitive properties, use a small JavaScript module and Blazor JS interop.
4. Initialize DOM-dependent listeners after interactive rendering, not during prerendering. Make listener setup safe across rerenders and remove listeners and dispose JS references when the owning component is disposed.
5. Marshal only the data the .NET component needs from `CustomEvent.detail`. Keep business validation and persistence in the existing .NET application path.
6. Verify behavior in the app's actual render mode. A page that renders the custom-element tag without registering its JavaScript still lacks the component's behavior.

## Integration checks

- Follow the repository's existing frontend build, static asset, Content Security Policy, and version-pinning conventions. Avoid adding an unpinned CDN dependency when the app already bundles dependencies.
- Check the exact component attributes, event names, and event payload in the installed VADS version. Do not assume a `va-*` custom event is available as a Blazor `@on...` event.
- Preserve the host application's accessibility, form, navigation, and security behavior around VADS components.
- For JS interop patterns, use the [Microsoft Blazor JS interop documentation](https://learn.microsoft.com/aspnet/core/blazor/javascript-interoperability/) alongside the [VADS web-component guidance](https://design.va.gov/about/developers/using-web-components).
