# Neon Warfare

A 2D action-platformer developed individually by **Yeray Fernandez** as an academic project during a specialization in video game programming.

## Gameplay demo

![Neon Warfare gameplay](media/Gameplay.gif)

## Screenshots

### Main menu

![Neon Warfare main menu](screenshots/main-menu.PNG)

| Gameplay | Combat |
| --- | --- |
| ![Gameplay and level environment](screenshots/gameplay.PNG) | ![Combat against enemies](screenshots/combat.PNG) |

## Gameplay systems

- Player movement, jumping, crouching and drop-through platforms.
- Directional shooting, enemy projectiles, health and temporary invulnerability.
- Enemy patrols, range-based attacks and trigger-based enemy activation.
- Level completion based on activated spawn zones and defeated enemies.
- Cinemachine camera offsets, animations, sound effects and scene-specific music.
- Main menu, options, game over and victory scenes.

## Technologies

Unity 6 (6000.0.67f1), C#, 2D physics, coroutines, Animator, Cinemachine 3.1.6 and Universal Render Pipeline.

## Getting started

1. Clone or download the repository.
2. Add the project folder in Unity Hub and open it with Unity 6000.0.67f1.
3. Allow Unity to import assets and restore packages.
4. Open `Assets/Scenes/MainMenu.unity` and enter Play Mode.

## Controls

| Action | Key |
| --- | --- |
| Move | A/D or left/right arrows |
| Jump | Space |
| Crouch | S |
| Drop through platform | S + Space |
| Shoot | J |

## Source code

Gameplay and management scripts are located in `Assets/Scripts/`. The project includes five scenes and sixteen gameplay and management scripts. Unity-generated IDE files and local user settings are excluded.

## Credits and status

Gameplay programming and project development: Yeray Fernandez. Third-party assets retain their respective rights; no blanket asset license is granted by this repository. Asset redistribution permission has been confirmed by the developer; individual asset attribution details are not documented in the supplied project.

The project was opened and tested in Unity 6 (6000.0.67f1); the developer confirmed that it runs correctly.
