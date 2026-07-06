# Rickshaw Runner

A 3-lane Unity endless runner where you drive a rickshaw, collect parts, avoid obstacles, and reach the finish under time and health constraints.

## Built With

- Unity 6 (Editor version `6000.3.9f1`)
- C# scripts in `Assets/Scripts`
- TextMeshPro UI

## Gameplay Summary

- Move through left, middle, and right lanes while auto-running forward.
- Collect rickshaw parts to increase your score.
- Avoid obstacles to preserve health.
- Win conditions:
  - Reach full score (`10/10`) for instant win, or
  - Cross finish line with at least minimum score (`5`).
- Lose conditions:
  - Health reaches 0, or
  - Timer runs out.

## Controls

- Move left: `A` or `Left Arrow`
- Move right: `D` or `Right Arrow`
- Jump: `Space`

## Project Structure

- `Assets/Scenes` - game scenes
- `Assets/Scripts` - gameplay scripts
- `Assets/Prefabs` - reusable objects
- `Assets/documentation/Rickshaw_Runner_Document.pdf` - project documentation

## How To Open

1. Open Unity Hub.
2. Add this folder as a project.
3. Open using Unity `6000.3.9f1` (or a compatible 6000.3 version).
4. Load the main gameplay scene from `Assets/Scenes` and press Play.

## Documentation

Detailed project documentation is included here:

- `Assets/documentation/Rickshaw_Runner_Document.pdf`

## Screenshots And Gameplay GIF

Project media can be added in the `media` folder.

- Add your screenshots and gameplay GIF files in `media`
- Naming and capture guidance is available in `media/README.md`

Once files are added, embed them in this README using markdown image tags, for example:

```md
![Gameplay](media/gameplay-loop.gif)
```

## Repository

GitHub repo: https://github.com/zohaibhassanpk/Rickshaw-Runner
