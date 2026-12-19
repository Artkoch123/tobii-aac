# JsonTobii · Gaze-controlled AAC

[Русская версия](README.ru.md) · Unity 2021.3.33f1 · C# · Tobii · 2024

A student prototype for augmentative and alternative communication (AAC). A person can compose a message by looking at picture cards. Holding the gaze on a card selects it. The message stays visible while the user switches categories.

![A gaze cursor selects Я, Люблю and Хлеб from three categories](docs/demo.gif)

**“Я люблю хлеб” — “I love bread.”** In this recording from May 2024, the circular cursor follows the gaze while the mouse pointer stays to the right. At 17 seconds the message is complete. Selecting the check mark clears the composition area.

## What the archive contains

I developed this prototype at Quantorium with guidance from my teacher. Development stopped when my teacher left and I lost access to the tracker. I tested the interaction with hardware. There was no evaluation with the intended users.

This snapshot uses a local dictionary. The recording illustrates the interaction in 2024. The dictionary and layout may differ from this snapshot. Server synchronization, guided learning and gradual vocabulary unlocking are outside this version.

| Where to look | What to follow |
| --- | --- |
| [SpinOnGaze.cs](Assets/Script/SpinOnGaze.cs) | Screen gaze point → Unity UI raycast → dwell selection |
| [Admin_script.cs](Assets/Script/Admin_script.cs) | Category switching, message composition, deletion and history |
| [Json_edit.cs](Assets/Script/Json_edit.cs) | Dictionary generation, reading and card creation |
| [cards3.json](Assets/cards3.json) | 89 word cards and 9 category records |

## Reproducing the original setup

1. Use Windows and Unity 2021.3.33f1. For gaze input, set up a compatible Tobii tracker and calibrate it. There is no mouse mode.
2. Obtain the compatible Tobii Unity SDK for Desktop separately. The original sample folders reference 5.0.0. Before opening Unity, place the unpacked package at `LocalSDK/tobiisdk/package.json` relative to the repository root. Its package name must be `com.tobii.gaming.sdk`. The [manifest](Packages/manifest.json) points there from Packages.
3. Open the repository root in Unity Hub. Import the SDK's **Gaze Point Data** sample through Package Manager. If Unity offers Safe Mode, use it to resolve missing dependencies. [Otsleshkavzgliada.cs](Assets/Script/Otsleshkavzgliada.cs) requires the sample's CloudPointVisualizer.
4. Open [SampleScene](Assets/Scenes/SampleScene.unity) and enter Play mode. Use **Считывание** to read the existing dictionary, then **iniDesctop** to create the cards. **Загрузка** regenerates cards3.json and overwrites edits.
5. Look at a category, then hold your gaze on a card. Check the message area at the bottom.

These steps follow the archived code and scene wiring. The repackaged copy has not been run with Unity or a tracker. The GIF can be viewed without installing anything.

## Known limitations

- Dwell and cooldown use frame counts, so the timings vary with frame rate.
- Saving to history sets the working list to null. Adding another card can fail.
- Image loading assumes the Unity Editor project layout on Windows. A standalone build has not been verified.

See [third-party materials](THIRD_PARTY.md) for attribution and dependency notes.
