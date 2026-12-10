# VADS form patterns and accessibility

Use this reference for form design or accessibility work. Keep production React implementation details separate from portable user-flow concepts.

## Form workflow

For a multi-step form, first identify the application's existing form framework and validation model. A common flow is:

1. **Introduction:** Explain what the form is for and what the user needs.
2. **Steps:** Group related fields into manageable sections and show clear progress.
3. **Review:** Let the user review and edit entered information before submission.
4. **Confirmation:** Confirm the outcome and explain what happens next.

Use existing VADS patterns when the project supports them. The VADS pattern catalog includes production `uiSchema`/JSON Schema patterns such as address, date of birth, and yes/no fields. Those exports are not drop-in components for MVC, Razor Pages, Blazor, or vanilla HTML.

When adapting a pattern to another stack:

- Preserve the user need and field semantics, not React-specific code or schema exports.
- Keep server-side validation authoritative in ASP.NET Core. Show field-level messages and return focus to the first invalid field after a failed submission.
- Keep progress labels, review/edit behavior, error handling, and confirmation consistent with the application's navigation model.
- Verify pattern maturity and current usage guidance before adopting a pattern; do not copy deprecated examples into new work.

## Accessibility checks

- Give every form field a visible, meaningful label and associate errors with the field.
- Use semantic headings in order and one page-level `h1`. Do not use a heading level only to achieve a visual size.
- Keep all actions available by keyboard, with a visible focus indicator and a logical focus order.
- When client-side navigation changes the page, move focus to a meaningful new heading. For errors that block the next action, such as a failed submit, move focus to the error summary or first invalid field; announce inline validation updates without moving focus. Avoid focusing large landmarks as a substitute for focusing the changed content.
- Use VADS components as documented; do not add redundant ARIA attributes or override built-in accessibility behavior without a tested need.
- Check contrast, zoom/reflow, keyboard interaction, and dynamic announcements for the page as a whole. A component's built-in accessibility does not establish that the surrounding page is accessible.

For implementation details, use the current [VADS pattern catalog](https://design.va.gov/patterns/) and [VADS accessibility guidance](https://design.va.gov/accessibility/).
