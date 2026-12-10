# React and vanilla web components

Use the section for the project's actual stack. React bindings and plain custom elements have different event and property APIs.

## Production React forms

- Inspect the project's React version, VADS bindings, and form-system conventions before changing code.
- Use the installed VADS React bindings when the project provides them. Follow their documented prop, ref, and custom-event conventions; do not assume the native custom-element API maps directly to React props.
- Production form patterns that use `uiSchema` and JSON Schema belong to the vets-website forms system. Reuse an existing production pattern when the project is in that stack.
- Treat production patterns as source guidance for field grouping, labels, validation, and user flow when working in another stack. Reimplement those concepts with that stack's own components and validation.

## Vanilla HTML, JavaScript, and TypeScript

- Load the VADS web-component library and register its custom elements once at application startup. Load the VADS CSS library through the project's asset pipeline.
- Use `va-*` elements directly in HTML. Use documented kebab-case attributes for primitive values and JavaScript properties for object or array values.
- Listen for the component's documented custom event with `addEventListener`. Read its documented `event.detail`; do not infer payload fields from another component's events.
- Clean up listeners when elements are removed or re-created by client-side navigation.

Example:

```html
<va-text-input label="Email address" name="email" type="email" required></va-text-input>
```

```js
const emailInput = document.querySelector('va-text-input');
emailInput.addEventListener('vaInput', (event) => {
  const value = event.detail.value;
  // Update application state with the current value.
});
```

## Shared checks

- Match the installed VADS package version and use components documented as appropriate for new work. Avoid deprecated or cautionary patterns unless the project has a documented reason to retain them.
- Use VADS CSS tokens and utility classes for consistent color, typography, spacing, and layout. Confirm exact names in the [design-token documentation](https://design.va.gov/foundation/design-tokens/), [utility guidance](https://design.va.gov/foundation/utilities/), and installed CSS library.
- Check component attributes against the installed package API and official component documentation before shipping changes.

For example, after loading `dist/tokens/css/variables.css` globally so the custom properties are defined, a project stylesheet can use a VADS token instead of a hard-coded color:

```css
.form-section {
  color: var(--vads-color-base);
  margin-block-start: var(--vads-spacing-2);
}
```
