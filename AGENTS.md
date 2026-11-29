# AGENTS.md

Persistent instructions for coding agents working in this repository. Claude
Code reads the equivalent `CLAUDE.md` in this same directory — keep the two in sync.

**Read [`README.md`](README.md) first.** It documents the per-game project
layout, the tag-per-activity convention, and the conventions these projects
model for students.

## What matters here

- **Unity is pinned to `6000.7.0b10`, deliberately**, until 6.7 final ships
  and the pin is re-evaluated; after that it stays fixed for 2026–27. Editor
  screenshots across `skynest-nexus` are tied to it. Don't open a project in
  a different editor version — Unity silently upgrades the project on open.
- **Every activity's end state is a git tag** (`junkyard/1-3`,
  `shooter/1-14`). Students download these as GitHub zips to recover a
  broken project, so a tag is made only after the step has been played and
  confirmed working in the editor.
- **The Unity CLI's Pipeline package (`com.unity.pipeline`) must never be in
  a commit.** It is for authoring only, and `unity projects create` adds it
  to every new project automatically. Before committing, check that
  `Packages/manifest.json` does not list it — every tagged commit is a zip a
  student downloads.
- **No Asset Store items. Art is CC0 or made by the instructor with PixelLab**
  (AI pixel art, allowed since 2026-11-28; PixelLab's terms let the creator use and
  share it for any purpose, so no license file is needed beside it). Everything else
  committed is CC0, with its license file alongside. Check every generated sprite
  frame by frame before committing it. The one exception is Unity's TMP
  Essential Resources (`Assets/TextMesh Pro/`, LiberationSans under the OFL),
  kept on purpose; see the README's *Assets* section.
- **`Library/`, `Temp/`, `Obj/`, `Logs/`, `UserSettings/` and build output
  are gitignored on purpose**, so tag zips stay small, clean projects.
- **Leave editor churn uncommitted.** ProjectSettings, URP settings, the TMP
  LiberationSans and Kenney Pixel SDF font assets, and
  `*/ProjectSettings/Packages/` change whenever the build target switches.
  They are deliberately not committed; commit only the files your step
  actually changed.
- **Fresh clone:** enable the hook (`git config core.hooksPath .githooks`),
  then add `"com.unity.pipeline": "1.0.1"` as the last dependency in each
  project's `Packages/manifest.json` and run
  `git update-index --skip-worktree <project>/Packages/manifest.json`, so the
  CLI works and the line never shows in `git status`.

## Relationship to the site repo

This repo is nested inside `skynest-nexus` as `unity-game-projects/` and is
gitignored there. Web builds of these projects are generated into the site's
`public/games/` and never committed to either repo.
