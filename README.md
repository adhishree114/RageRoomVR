# Rage Room VR

A virtual reality rage room for Meta Quest. Pick up a bat, choose your soundtrack, and smash as much as you can before the clock runs out. The point is to have fun and let off steam in the safest way possible, with no broken glass and nothing to clean up.

![The player's view inside the Rage Room: crates, a fridge, microwave, table, chair, TV and dishes waiting to be smashed, with the timer and smash counter on the wall](Docs/screenshot.png)

## How to play

1. **Grab the bat.** You start the game holding a bat.
2. **Choose your music.** There are three music buttons in the room. Hit one with the bat to play that track.
3. **Smash things.** Swing at the objects around the room. A hit has to be hard enough to count: a slow tap won't break anything.
4. **Beat the clock.** You have **2 minutes**. The counter at the top shows how many things you've smashed so far.
5. **See your score.** When time runs out, the game shows how many things you smashed. Hit the replay button with the bat to play again.

Your goal is to smash as many items as possible before the time is up.

## Controls

| Action | Control |
| --- | --- |
| Move around the room | Left thumbstick (moves where you're facing) |
| Swing the bat | Swing your controller |
| Pick a song / replay | Hit the button with the bat |

## Requirements

- **Headset:** Meta Quest (built for Android with the Meta XR SDK and OpenXR)
- **Unity:** 6000.5.10f1 (Unity 6), with Android Build Support installed
- **Packages:** Meta XR SDK (`com.meta.xr.sdk.all` 210.0.0) and OpenXR (`com.unity.xr.openxr` 1.19.0). Unity installs these from `Packages/manifest.json` when you open the project.

## Running the project

1. Clone the repo:
   ```bash
   git clone https://github.com/adhishree114/RageRoomVR.git
   ```
2. Open the folder in Unity Hub with Unity 6000.5.10f1. The first open takes a while because Unity rebuilds the `Library` folder.
3. Open `Assets/Scenes/SampleScene.unity`.
4. To play on the headset, connect your Quest with Developer Mode on, go to **File → Build Profiles**, choose **Android**, and press **Build and Run**.

## Project structure

| Script | What it does |
| --- | --- |
| `Assets/GameManager.cs` | Runs the 2-minute timer, keeps the score, and shows the end screen |
| `Assets/Breakable.cs` | Put this on any object that can be smashed. It breaks and adds a point when the bat hits it fast enough |
| `Assets/BatSpeed.cs` | Tracks how fast the bat is moving |
| `Assets/MusicButton.cs` | Plays its song when the bat hits it |
| `Assets/ReplayButton.cs` | Restarts the game when the bat hits it |
| `Assets/RigMove.cs` | Moves the player with the thumbstick and keeps them inside the room |

## Asset credits

This project uses these third-party asset packs, included under `Assets/`:

- Diabolical Games
- Retro Kitchen Props
- PolyKebap
- Pekdata
- HermesTrismegistus
- TextMesh Pro (Unity)

All rights to these assets belong to their creators.
