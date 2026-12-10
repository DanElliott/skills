# VADS theme for Radzen

Use this when a Blazor app keeps Radzen.Blazor components (buttons, alerts) but styles them with a standalone CSS file aligned to VADS, instead of `<RadzenTheme>`. File names, versions, and values below are examples: verify each against the installed `Radzen.Blazor`, `web-components`, and VADS assets packages.

## Standalone theme workflow

1. **Find the base theme files.** In the installed Radzen package (for example `~/.nuget/packages/radzen.blazor/<version>/staticwebassets/css/`), pick a base theme such as `material-base.css` or `standard-base.css`. Radzen 13.x has no `components-base.css`; don't reference it. List the folder rather than assuming names.
2. **Split the base theme.** Separate (a) the component rules and (b) the `:root` variable block of `--rz-*` custom properties. Keep the component CSS as-is in one file and put the variable block in a small, readable file of the app's own (for example `vads-theme.css`).
3. **Load both in place of `<RadzenTheme>`.** Link the component CSS, then the variable file, in the document head. Keep `_content/Radzen.Blazor/Radzen.Blazor.js`.
4. **Resolve font paths.** Radzen `@font-face` rules use relative URLs (such as `fonts/MaterialSymbolsOutlined.woff2`). When the CSS is copied elsewhere, the URLs break and ligature icons render as literal words ("info"). Copy the icon fonts from the package's `staticwebassets/css/fonts/` (verify the path) into the app's `wwwroot`, and rewrite the `src: url(...)` paths to match the served location.
5. **Self-host the document font.** Inspect the installed VADS assets for Public Sans, verify the font paths, and copy the files into `wwwroot/fonts`. For the variable `PublicSans.woff2`, declare `@font-face` with `font-weight: 100 900`; if the package instead provides static Regular and Bold files, declare separate faces at weights 400 and 700. Preserve any asset-specific `unicode-range`.
   Set `body { font-family: "Public Sans", sans-serif; }` for buttons and alerts outside `RadzenLayout`. Done when the actual font URLs serve HTTP 200, `document.fonts` reports the used Public Sans face or faces as `loaded`, and computed button/alert weights match the intended 400 and 700 styles (see Verify).

## VADS sources of truth

- **Component values:** read exact padding, radius, font size, weight, and colors from the compiled component CSS in the installed `web-components` npm package (for example `va-button` and `va-alert` stylesheets under its `dist`). Don't guess.
- **Tokens:** read color tokens from the VADS CSS library's token file rather than hard-coding hex values from memory.

## Token mapping to `--rz-*`

Map VADS tokens onto the Radzen variables in the variable file:

| Radzen variable group | VADS source |
| --- | --- |
| `--rz-primary` (and light/dark/darker) | VADS primary blue and its darker variants |
| `--rz-secondary` | VADS secondary (red/accent) |
| `--rz-info` | VADS info blue |
| `--rz-success` | VADS green |
| `--rz-warning` | VADS gold |
| `--rz-danger` | VADS red (see contrast note) |
| neutrals (`--rz-base-*`, `--rz-text-*`, `--rz-border-*`) | VADS grays and base text color |
| focus outline color | VADS focus color |

Contrast caveat: white text on the VADS orange danger color is about 4.2:1, below the 4.5:1 AA minimum for normal text. Use a darker VADS red for `--rz-danger`, keep the VADS orange as the light variant, and note the deviation in the theme file.

## Button mapping (`va-button`)

Match the compiled `va-button` CSS: Public Sans, weight 700, `1rem` font size, VADS padding, and VADS border radius. Map the primary, secondary, and danger button colors from the tokens above, and the focus outline to the VADS focus color.

For navigation rendered as a link-styled button, use the [RadzenLink specificity and nested-span checks](../../radzen-blazor/SKILL.md#radzen-specific-checks), then complete the per-button comparison below.
Arrow-style links (for example Create an account, PIV, CAC) use a chevron `›` inside a filled circle and weight 700; inline and help-list links use weight 400.

## Alert mapping (`va-alert`)

Match the compiled `va-alert` CSS: a tinted background per severity, a thick left bar in the severity color, dark text, and VADS font sizes and spacing. Confirm the alert icon glyphs load (see the font step above).

For an info alert, use a flex row with a leading 20px dark circle “i” icon marked `aria-hidden="true"`, an 8px `info` left border, and an `info-lighter` background; resolve colors from VADS tokens.

## Verify

- Build the project and follow the [tracked dev-server lifecycle](../../radzen-blazor/SKILL.md#workflow) for browser checks.
- If configured Chrome is missing, install Playwright's Chromium or Firefox (`npx playwright install chromium firefox`) and launch the installed browser; Playwright MCP supports `--browser firefox` or an existing portable/alternate Chrome via `--executable-path /path/to/chrome`.
- After navigation, wait for Blazor static SSR navigation to settle, then `await document.fonts.ready` before measuring with `evaluate`; this avoids navigation destroying the execution context.
- Capture screenshots covering every button and compare each one's `getComputedStyle` against the source: `background`, `color`, `text-decoration`, `font-family`, `font-size`, and `font-weight`. Done when every button matches the source's appearance and typography.
- Complete the document-font step's asset and loaded-face criteria; also confirm theme CSS serves HTTP 200, button/alert computed fonts are Public Sans, the icon face in `document.fonts` is `loaded`, and alert icons render as glyphs.
- HTTP checks (for example `curl`) establish asset availability only; report rendered styles and font verification as incomplete until the browser checks pass.

## Out of scope

Components other than buttons and alerts, `va-*` elements inside Blazor (see [aspnet-core.md](aspnet-core.md)), replacing Radzen components with `va-*`, and dark mode.
