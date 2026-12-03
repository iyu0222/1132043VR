# VR Puzzle Room

IN309 Virtual Reality course project (Unity 2022.3.62f3, XR Interaction Toolkit 2.6.5).

## Week 12 – UI & Dialogue System
- **Welcome Panel**: how-to-play info, closed with the *Got it!* button.
- **Dialogue System**: speaker tag, typing effect, *Next* / *Close*, and a *Talk to the Guide* button to restart (`Assets/Scripts/DialogueManager.cs`).

## Week 13 – Talk to an NPC
- **NPC**: Mixamo character (`Assets/NPC.fbx`, Humanoid rig, looping *Talking* clip) standing on the right side of the room, facing the player start, with the dialogue box in front of her.
- **Animator**: `Assets/NPC_Animator.controller` plays the `mixamo_com` clip on start.
- **Talk when near**: `DialogueManager.cs` checks the horizontal distance between the player (Main Camera) and the NPC. Within *Interaction Distance* (2 m) the *Talk to the Guide* button appears; clicking it starts the dialogue. Walking away hides the button and closes the dialogue.
- *Auto Start When Near* (off by default in the scene) opens the dialogue automatically when the player comes close.

## Open the project
1. Clone this repo.
2. Open the folder with Unity Hub (Unity 2022.3.62f3).
3. Open `Assets/Scenes/SampleScene.unity` and press Play.

`VR_Puzzle_Room_Week13.unitypackage` contains the current assets for importing into another project (`VR_Puzzle_Room_Week12.unitypackage` is the Week 12 version).
