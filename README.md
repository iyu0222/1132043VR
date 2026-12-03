# VR Puzzle Room

IN309 Virtual Reality course project (Unity 2022.3.62f3, XR Interaction Toolkit 2.6.5).

## Week 12 – UI & Dialogue System
- **Welcome Panel**: how-to-play info, closed with the *Got it!* button.
- **Dialogue System**: speaker tag, typing effect, *Next* / *Close*, and a *Talk to the Guide* button to restart (`Assets/Scripts/DialogueManager.cs`).

## Week 13 – Talk to an NPC
- **NPC**: Mixamo character (`Assets/NPC.fbx`, Humanoid rig, looping *Talking* clip) standing behind the dialogue box, facing the player.
- **Animator**: `Assets/NPC_Animator.controller` plays the `mixamo_com` clip on start.
- The dialogue system from Week 12 is unchanged: on Play the dialogue opens in front of the NPC; *Talk to the Guide* starts it again.

## Open the project
1. Clone this repo.
2. Open the folder with Unity Hub (Unity 2022.3.62f3).
3. Open `Assets/Scenes/SampleScene.unity` and press Play.

`VR_Puzzle_Room_Week13.unitypackage` contains the current assets for importing into another project (`VR_Puzzle_Room_Week12.unitypackage` is the Week 12 version).
