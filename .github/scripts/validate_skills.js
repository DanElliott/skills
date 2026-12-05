const fs = require("node:fs");
const path = require("node:path");

const root = path.resolve(__dirname, "../..");
const skillsDir = path.join(root, "skills");
const namePattern = /^[a-z0-9]+(?:-[a-z0-9]+)*$/;

function validate() {
  const errors = [];
  if (!fs.existsSync(skillsDir) || !fs.statSync(skillsDir).isDirectory()) {
    return ["Missing skills/ directory."];
  }

  const entries = fs.readdirSync(skillsDir, { withFileTypes: true });
  const skillDirs = entries.filter((entry) => entry.isDirectory());
  for (const entry of entries) {
    if (!entry.isDirectory()) {
      errors.push(`Unexpected file in skills/: ${entry.name}`);
    }
  }
  if (skillDirs.length === 0) {
    errors.push("No skill directories found in skills/.");
  }

  for (const entry of skillDirs) {
    const skillName = entry.name;
    const skillDir = path.join(skillsDir, skillName);
    if (!namePattern.test(skillName)) {
      errors.push(`${skillName}: directory name must be lowercase kebab-case.`);
    }

    const skillFile = path.join(skillDir, "SKILL.md");
    if (!fs.existsSync(skillFile) || !fs.statSync(skillFile).isFile()) {
      errors.push(`${skillName}: missing SKILL.md.`);
      continue;
    }

    const relativePath = path.relative(root, skillFile);
    const lines = fs.readFileSync(skillFile, "utf8").split(/\r?\n/);
    if (lines[0] !== "---") {
      errors.push(`${relativePath}: frontmatter must start with --- on line 1.`);
      continue;
    }

    const end = lines.indexOf("---", 1);
    if (end === -1) {
      errors.push(`${relativePath}: frontmatter is missing its closing ---.`);
      continue;
    }

    const frontmatter = lines.slice(1, end).join("\n");
    const fields = {};
    for (const field of ["name", "description"]) {
      const matches = [...frontmatter.matchAll(new RegExp(`^${field}:\\s*(.*)$`, "gm"))]
        .map((match) => match[1].trim().replace(/^(['"])(.*)\1$/, "$2"));
      if (matches.length !== 1 || !matches[0]) {
        errors.push(`${relativePath}: frontmatter needs one non-empty ${field} field.`);
      } else {
        fields[field] = matches[0];
      }
    }

    if (fields.name !== skillName) {
      errors.push(`${relativePath}: name must match directory (${JSON.stringify(skillName)}).`);
    }
  }

  return errors;
}

const errors = validate();
if (errors.length > 0) {
  console.error(errors.map((error) => `ERROR: ${error}`).join("\n"));
  process.exitCode = 1;
} else {
  console.log("All skill folders and frontmatter are valid.");
}
