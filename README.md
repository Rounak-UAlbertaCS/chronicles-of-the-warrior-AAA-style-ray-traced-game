# Chronicles of the Warrior: A AAA-Style Ray-Traced Action Game

**A cinematic third-person action game with real-time DirectX 12 ray tracing, HRTF spatial audio and DualSense haptics, built in Unity 6 HDRP.**

![Unity](https://img.shields.io/badge/Unity-6000.6.0f1-black?logo=unity)
![HDRP](https://img.shields.io/badge/HDRP-17.6-2E4372)
![DirectX 12](https://img.shields.io/badge/DirectX-12%20DXR-2E4372)
![Platform](https://img.shields.io/badge/Platform-Windows%2064--bit-2E4372)

A knight and a samurai fight the same enemy, the Dread Knight, across four time-linked worlds. The worlds are joined by in-engine transitions instead of loading screens, and the last one reveals who the warrior really is.

**Designed and developed by Rounak Mazumder.** Made for the MM 806 (Virtual/Augmented Reality and Telepresence) group project at the University of Alberta.

![The samurai at the Sunset Shore](docs/images/samurai.jpg)

| | |
|---|---|
| ![Pond Glade](docs/images/pond-glade.jpg) | ![Time portal between worlds](docs/images/time-portal.jpg) |
| ![Riding at sunset](docs/images/sunset-ride.jpg) | ![Duel at the Sunset Shore](docs/images/sunset-duel.jpg) |
| ![Ruined Temple](docs/images/ruined-temple.jpg) | ![The Sanctum of Light](docs/images/sanctum.jpg) |

## Play the game

**[Download for Windows (707 MB)](https://github.com/Rounak-UAlbertaCS/chronicles-of-the-warrior-aaa-style-ray-traced-game/releases/latest/download/ChroniclesOfTheWarrior-v1.0-Windows.zip)**, extract the whole folder and run `ChroniclesOfTheWarrior.exe`. It needs DirectX 12, and a ray-tracing GPU is recommended. The game is not code-signed, so Windows may show a SmartScreen warning.

## Gameplay videos

| Version | Video |
|---|---|
| Desktop (HDRP) | [Watch](https://drive.google.com/file/d/1qmYMHV-TpUTnO2HEPk62tfUwbrY7VGoC/view) |
| VR (Meta Quest 3) | [Watch](https://drive.google.com/file/d/1g0Fs1WpaH5DNZVSDnoocB1mu_Mib4I1k/view) |
| Android | [Watch](https://drive.google.com/file/d/1unl-IOr9ZgS0X5NhWBSC6mA6ZiAItskR/view) |

This repository holds the **desktop HDRP version**. The VR and Android versions come from a separate URP port that is not included here.

## What is in this repository

The original work: all gameplay, AI, rendering and editor-tool **C# code**, the custom shaders, the four scenes, animation controllers, lighting and project settings, and the generated church and temple geometry.

**Third-party models, animations, textures, sounds and plugins are not included**, because their licences belong to their authors. The code and scenes can be read as they are, but the game will not run from this repository alone. To play it, use the Windows download above.

## Project report

[Read the full report (PDF)](Chronicles_of_the_Warrior_Report.pdf): architecture, ray tracing, spatial audio, haptics, VR design and evaluation.

## The four worlds

| # | World | Scene |
|---|---|---|
| 1 | Pond Glade | `PondGlade` |
| 2 | Sunset Shore | `KnightSunsetShore` |
| 3 | Ruined Temple | `KnightRuinedTemple` |
| 4 | The Sanctum of Light | `KnightChurch` |

## Features

- **Ray tracing (DXR):** reflections, global illumination, shadows and ambient occlusion, with volumetric fog and god rays. Can be switched on or off during play.
- **Spatial audio:** Steam Audio with HRTF, so sounds can be placed by direction, plus music that adapts to the fight.
- **Haptics:** DualSense rumble and lightbar feedback for hits, blocks and story moments.
- **Cloth physics:** PhysX cloth cape with body colliders and wind.
- **Combat:** lock-on, combos, heavy attacks, parries, dodges, hit-stop and mounted combat.
- **Boss AI:** a state-machine enemy with two combat phases.
- **Companions:** a wolf that guides and fights beside you, and a rideable horse.

## Controls

| Action | DualSense | Keyboard and mouse |
|---|---|---|
| Move | Left Stick | W A S D |
| Camera | Right Stick | Mouse |
| Light attack | Square | Left Click |
| Heavy attack | Circle | Right Click |
| Kick | Cross | T |
| Jump slam | Triangle / Touchpad | G |
| Block / parry | L1 | F |
| Dodge | R1 | Tap Shift |
| Sprint | R2 / L3 | Hold Shift |
| Spin attack | L2 | R |
| Swirl strike | R3 | J / Mouse Back |
| Sword thrust | Create | L |
| Lock on | L1 + R1 | Tab / Middle Click |
| Switch weapon | D-Pad Left / Right / Down | 1 / 2 / 3 |
| Mount horse | D-Pad Up | H |
| Samurai stance | - | Y |
| Wolf companion (Temple, night) | Create | Q |
| Pray (finale) | Create | Q |
| Pause | Options | Esc |
| Ray tracing on / off | Hold Options | F1 |

## Requirements

- Windows 64-bit with DirectX 12
- A ray-tracing (RTX-class) GPU for the full visuals
- Unity **6000.6.0f1** with Windows Build Support
- Optional: DualSense controller over USB, and headphones for spatial audio

## Opening the project

1. Clone the repository and open the folder in Unity Hub with Unity 6000.6.0f1. The first import takes a while.
2. Import Steam Audio and the third-party packs listed under [credits](#third-party-assets-and-credits). Until then, Unity will report missing scripts, models and materials.
3. Models and animations imported again get new IDs in Unity, so they must be reassigned in the scenes, prefabs and animation controllers. The setup tools in `Assets/Editor/` automate much of this.
4. Open `Assets/Scenes/PondGlade.unity`.

### Build for Windows

With all assets in place, use **File > Build Profiles** in Unity, or run this from the project folder with the editor closed:

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.6.0f1\Editor\Unity.exe" -batchmode -projectPath . -executeMethod BuildGame.Win64 -logFile build.log
```

The game is written to `Desktop\ChroniclesOfTheWarrior\ChroniclesOfTheWarrior.exe`.

## Project structure

```
Assets/
  Scenes/        The four game worlds
  Scripts/
    Knight/      Player, input, camera, weapons, cape, haptics, HUD
    Enemy/       Dread Knight AI and boss HUD
    Horse/       Horse companion
    Environment/ World transitions, menus, music, ray tracing toggle
  Editor/        Scene builders, setup tools and the build script
  Environment/   Generated church and temple geometry
  Characters/    Animation controllers and prefabs (models not included)
  Settings/      Lighting, volume profiles and effect materials
  Resources/     Ending cards and move sets
docs/images/     Screenshots
Packages/        Unity package list
ProjectSettings/ Unity project settings
```

## Developer

**Rounak Mazumder** built this desktop version: architecture, gameplay and combat, boss and companion AI, world building, ray-traced rendering, spatial audio, haptics, cloth physics, UI and the Windows build.

Third-party models, animations, effects and sounds are credited below.

## Third-party assets and credits

Each asset stays under its own licence. Unity Asset Store packs may not be redistributed, so download them with your own account.

- **Environments:** Terrain Sample Asset Pack, Objective Environment, ALP foliage, Nature Starter Kit 2, Snow Mountain, DoubleL, DreamTree2, ReedsGen04 Reeds, Wolf, Weapons
- **Temple models and textures (CC0, Poly Haven):** fern, gothic statue, mossy rocks, castle wall, cobblestone and sandstone
- **Animations and effects:** Mixamo; EEJANAI Team Free Sword and Free Fighter Animations; Vefects; Free Slash VFX; PyroParticles
- **Character models (CC BY 4.0, Sketchfab):** "Dark Knight - Spiked Black Armored Warrior" by Pigcraft; "The Forgotten Knight" by Igor Oskolskiy (dark_igorek); "Saumurai" by fletcherkinnear; "Menpo - Samurai Mask" by denis_cliofas; "Horse" by Henry S (henry_7). Models were decimated, edited and rigged to the Mixamo skeleton.
- **Spatial audio:** [Steam Audio](https://valvesoftware.github.io/steam-audio/) by Valve
- **Voices:** Microsoft Edge neural text-to-speech
- **Music:** Choral chant by nickpanek (Pixabay); "Taiko drums (seamless loop)" by jobro (CC BY 3.0, OpenGameArt)
- **Sound effects (OpenGameArt):** RPG Sound Pack by artisticdude (CC0); 100 CC0 SFX by rubberduck (CC0); Magic SFX Preview Pack by ViRiX (CC BY 3.0); Beach Ocean Waves by jasinski via qubodup (CC0); Solo Seagull Sound Effects by Rango Mango (CC0); Water Step Splashes, Blender Foundation / Yo Frankie! (CC BY 3.0)

## Licence

Coursework project. No open-source licence is granted for the original code. Third-party assets remain under their own licences.
