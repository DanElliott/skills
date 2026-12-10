# VADS theme for Radzen

Use this when a Blazor app keeps Radzen.Blazor components (buttons, alerts) but styles them with a standalone CSS file aligned to VADS, instead of `<RadzenTheme>`. File names, versions, and values below are examples: verify each against the installed `Radzen.Blazor`, `web-components`, and VADS assets packages.

## Standalone theme workflow

1. **Find the base theme files.** In the installed Radzen package (for example `~/.nuget/packages/radzen.blazor/<version>/staticwebassets/css/`), pick a base theme such as `material-base.css` or `standard-base.css`. Radzen 13.x has no `components-base.css`; don't reference it. List the folder rather than assuming names.
2. **Split the base theme.** Separate (a) the component rules and (b) the `:root` variable block of `--rz-*` custom properties. Keep the component CSS as-is in one file and put the variable block in a small, readable file of the app's own (for example `vads-theme.css`).
3. **Load both in place of `<RadzenTheme>`.** Link the component CSS, then the variable file, in the document head. Keep `_content/Radzen.Blazor/Radzen.Blazor.js`.
4. **Resolve font paths.** Radzen `@font-face` rules use relative URLs (such as `fonts/MaterialSymbolsOutlined.woff2`). When the CSS is copied elsewhere, the URLs break and ligature icons render as literal words ("info"). Copy the icon fonts from the package's `staticwebassets/css/fonts/` (verify the path) into the app's `wwwroot`, and rewrite the `src: url(...)` paths to match the served location.
5. **Set the document font.** Radzen buttons and alerts inherit `font-family` from the document. Radzen only sets it inside `RadzenLayout`/its body component, so outside that layout add an explicit rule: `body { font-family: "Public Sans", sans-serif; }`. Without it they fall back to the browser default (serif).

## VADS sources of truth

- **Component values:** read exact padding, radius, font size, weight, and colors from the compiled component CSS in the installed `web-components` npm package (for example `va-button` and `va-alert` stylesheets under its `dist`). Don't guess.
- **Font:** obtain Public Sans from the VADS assets package (the `@department-of-veterans-affairs/css-library` / assets fonts, verify the package and path), copy the `.woff2` into `wwwroot/fonts`, and declare it with `@font-face`. Self-host it.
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

## Alert mapping (`va-alert`)

Match the compiled `va-alert` CSS: a tinted background per severity, a thick left bar in the severity color, dark text, and VADS font sizes and spacing. Confirm the alert icon glyphs load (see the font step above).

## Verify

- The project builds. If a running dev server locks the build output (file in use errors), stop it and rebuild; don't misread this as a code failure.
- The theme CSS and font files are served with HTTP 200.
- With a headless browser, check the computed `font-family` of a button and an alert is Public Sans, the colors match the VADS tokens, `document.fonts` shows Public Sans and the icon font as loaded, and alert icons render as glyphs, not words.
- Without a headless browser installed, fetch the served CSS and font URLs (for example with `curl`) and confirm 200 responses, correct paths, and the `@font-face` rules.

## Out of scope

Components other than buttons and alerts, `va-*` elements inside Blazor (see [aspnet-core.md](aspnet-core.md)), replacing Radzen components with `va-*`, and dark mode.
