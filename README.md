# Idle Plane Game

## Overview
The game is a sample, experimental project to explore how to use the ArcGIS Maps SDK in game development. The aim was to create something simple, yet realistic and calming. The gameplay consists of controlling a small plane, which glides over New York City, while enjoying a peaceful, lo-fi track softly playing in the background and it is meant to explore the possibilities of adding real maps to indie games.

## Features
- Realistic plane steering mechanics
- Addition of real satellite mapping imagery

## Gameplay
The essence of the game is to get a chance to experience tranquility through the calmness of the soundtrack and the monotone gliding of the plane. The main idea is to detach from the reality and just peacefully glide and find a minute to clear your thoughts.

## Technologies Used
- **Unity Version**: 2022.3.62f3
- **Notable Packages/SDKs**:
  - ArcGIS Maps SDK
  - Esri HP Framework

## Installation & Setup

### Prerequisites
- Unity 2022.3.62f3
- ArcGIS Maps SDK for Unity (see installation steps below)

### Running the Project
1. Clone the repository
2. Open the project in Unity Hub
3. Unity will automatically import the required packages listed in `manifest.json`
4. **Install ArcGIS Maps SDK**:
   - Download the ArcGIS Maps SDK for Unity from [Esri's website](https://developers.arcgis.com/unity/)
   - In Unity, go to `Window > Package Manager`
   - Click the `+` button and select `Add package from tarball...`
   - Select the downloaded ArcGIS Maps SDK package file
5. Open the main scene located at `Assets/OutdoorsScene.unity`
6. Press Play to run the game in the editor


## Controls
- Press W to increase the flight altitude
- Press S to decrease the flight altitude
- Press A to steer the plane to the left
- Press D to steer the plane to the right
- Press Shift to boost the speed of the plane (give it a kickstart)

## Project Structure
```
Assets/
├── PlaneAsset/          # 3D model and materials of the airplane used in the game
├── Resources/           # Resources and configuration required to render the ArcGIS Map
├── Scripts/             # C# gameplay scripts
├── Settings/            # Unity HDRP quality presets and configuration for rendering
├── Sounds/              # Audio files for the game
└── TutorialInfo/        # Unity sample project assets

Packages/
├── com.esri.arcgis-maps-sdk/          # ArcGIS Maps SDK for Unity; provides real-world mapping and satellite imagery
├── manifest.json                      # Unity package manifest file, defines package dependencies for the project
└── packages-lock.json                 # File that specifies versions of the installed packages for the project
```

## Credits
- **Developer**: Anastasia Stepanova
- **Assets**:
  - Planes & Choppers - PolyPack by Alstra Infinite
  - Childish Gambino - Redbone | Lofi cover | Instrumental | AKAIA Music by AKAIA Music
  - Airplane - Cessna 172, Flying, Engine Humming, Idling, Binaural by Sound Spark

## Contact
- anastasija.stepanova777@gmail.com
- https://github.com/stepanovanast

---

*Last updated: 16/02/2026*
