# Astral Warzone

![Astral Warzone banner](docs/images/banner.svg)

**Astral Warzone** is an online multiplayer first-person arena shooter. Players create or join a room from the main menu, and everyone fights in a free-for-all deathmatch until someone reaches the kill target or the timer runs out. Then a new round starts, and it can switch to a different map.

## Features

- **Free-for-all deathmatch** for up to 8 players per room
- **Room settings chosen by the host**: map, kills needed to win (1–30) and match length (1–10 minutes)
- **Three weapons**: pistol, SMG and sniper, with heat and overheat, recoil and aim-down-sights
- **Headshots** do extra damage, and hits show damage indicators pointing to the attacker
- **Live scoreboard**, kill feed, minimap and a night vision mode
- **Four maps** in the room list, with rounds that can rotate between them

![Controls](docs/images/controls.svg)

## How a match plays out

![Match flow](docs/images/match-flow.svg)

## Tech stack

| Part | Technology |
|---|---|
| Engine | Unity 6.5 (6000.5.0f1) |
| Rendering | Universal Render Pipeline 17.5 |
| Networking | Photon PUN 2 (Photon Realtime and Chat) |
| Input | Unity Input System for movement, legacy Input for shooting and camera |
| UI and effects | TextMesh Pro, DOTween |

## Project structure

| Path | What is inside |
|---|---|
| `Assets/Scripts/` | All game code |
| `Assets/Scenes/` | `Main Menu` plus the map scenes |
| `Assets/Resources/` | Networked prefabs spawned by name (player, impact, death effect) |
| `Assets/Prefabs/` | Local prefabs such as bullet impacts, kill log and HUD parts |
| `Assets/Photon/` | Photon PUN 2 SDK |
| `Assets/Imported/` | Art and model packs |

## Getting started

1. Install **Unity 6.5 (6000.5.0f1)** with the Build Support module for your platform.
2. Clone this repository and open the folder in Unity Hub.
3. Create a free app at [photonengine.com](https://www.photonengine.com/) and add your **PUN App ID** to the Photon server settings in the project.
4. Open `Assets/Scenes/Main Menu.unity` and press Play.
5. Create a room from the menu, then join it from a second build or editor window.

## Assets and credits

- Low Poly FPS Lite, Udemy Online Game Assets, Kenney animated characters, Fantasy Skybox FREE and a sci-fi pack are used for art. Each keeps its own license in its folder under `Assets/Imported/`.
- Networking by [Photon PUN 2](https://www.photonengine.com/pun).
- Tweening by [DOTween](http://dotween.demigiant.com/).
