# BalloonDog

This workspace contains a Unity hyper-casual runner project.

## Files created
- `Assets/Scripts/PlayerController.cs`
- `Assets/Scripts/ObstacleSpawner.cs`
- `Assets/Scripts/GameManager.cs`
- `Assets/Scripts/Obstacle.cs`
- `Packages/manifest.json`
- `ProjectSettings/ProjectSettings.asset`

## How to use
1. Open this folder in Unity.
2. Create a new scene and add a `Player` object with a `CharacterController`.
3. Add the `PlayerController` script to the player.
4. Create an obstacle prefab and add the `Obstacle` script to it.
5. Add the `ObstacleSpawner` object and assign the prefab.
6. Add the `GameManager` object to the scene.

## Notes
- Use left/right arrow keys and space to jump.
- The game spawns obstacles in three lanes.
- Score increases over time.
