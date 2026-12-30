# mars-explorer-dev

A complete remake of one of my favorite games, Mars Explorer, built from scratch as a personal learning project.

## Opening the Unity project

This project uses **Unity 2022.3.46f1** (recorded in `ProjectSettings/ProjectVersion.txt`). Clone the full repository, then use Unity Hub's **Add** action to open the repository root—the folder containing `Assets`, `Packages`, and `ProjectSettings`. Do not open the `Assets` folder by itself.

```sh
git clone https://github.com/araustin01/mars-explorer-dev.git
cd mars-explorer-dev
```

A Unity project needs more than its assets. In particular, these files are tracked and must be present in a clone:

- `ProjectSettings/ProjectVersion.txt`
- `ProjectSettings/ProjectSettings.asset`
- `ProjectSettings/EditorBuildSettings.asset`
- `Packages/manifest.json`
- `Assets/Scenes/SampleScene.unity` and its `.meta` file

`Library`, `Logs`, generated `.csproj`/`.sln` files, and editor user settings are generated locally; they are not required to open a fresh clone.

If a clone appears to contain only `Assets`, make a fresh full clone and check the required files before opening it. On Windows PowerShell, these commands should all return `True`:

```powershell
Test-Path ProjectSettings/ProjectVersion.txt
Test-Path Packages/manifest.json
Test-Path Assets/Scenes/SampleScene.unity
```

## Housekeeping

- Keep `ProjectSettings/` and `Packages/` tracked. Ignoring either directory can produce an incomplete Unity project.
- Keep generated editor settings (`UserSettings/`), Blender backups (`*.blend1`), `Library/`, and `Logs/` out of version control.
- Commit Unity assets together with their `.meta` files so scene and prefab references remain stable.
- Review `git status` before committing; Unity can modify scenes, project settings, and editor layouts as a side effect of opening the project.
