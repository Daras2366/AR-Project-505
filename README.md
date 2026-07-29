# Engine Overhaul AR

**Engine Overhaul AR** is a marker-based mobile training application for learning the guided overhaul of common engine components. Point an Android device at one of the supplied image targets to place its interactive 3D procedure in the real world, then follow the on-screen instructions and highlighted tools step by step.

## Training modules

| Image target | Procedure | What learners practise |
| --- | --- | --- |
| Fuel Feed Pump | Fuel feed pump overhaul | Cleaning, disassembly, inspection, measurement, lubrication, and reassembly |
| Oil Pump | Oil pump overhaul | Cover removal, pressure-relief-valve work, clearance and thickness measurements, and reassembly |
| Supercharger | Supercharger overhaul | Housing and rotor work, bearing lubrication, and clearance inspection |

Each module includes:

- A guided, multi-step procedure with required tool and size information.
- Visual highlighting of the next tool to use.
- Start, next, and previous controls for progressing through the procedure.
- Marker-tracking feedback when the target is found or lost.
- An oil-pump gear-inspection interlude. The current implementation presents a timed, simulated inspection report; it is not a live AI or camera-analysis model.

## Built with

- [Unity](https://unity.com/) **6000.3.20f1** (Unity 6.3 LTS)
- [Vuforia Engine](https://developer.vuforia.com/) **11.4.4**
- Unity Input System, TextMesh Pro, and uGUI
- Android (minimum SDK 30; ARM64 is enabled)

## Getting started

### Prerequisites

- Unity Hub with Unity **6000.3.20f1** installed, including Android Build Support, Android SDK & NDK Tools, and OpenJDK.
- A Vuforia Developer account and an appropriate development license key.
- An Android device with a rear camera.

### Open the project

1. Clone or download this repository.
2. In Unity Hub, select **Add** and choose the repository root.
3. Open it with Unity **6000.3.20f1**. Unity will restore the packages listed in `Packages/manifest.json`, including the local Vuforia Engine package.
4. Configure the project’s Vuforia license key in Unity before running on a device. Use a development key for local testing and never commit a private production key.
5. Open `Assets/Scenes/MainARScene.unity` if it does not open automatically.

### Run in the Editor

Vuforia’s Play Mode camera can be used for basic interaction checks, but a physical Android device and printed/displayed target give the most representative tracking result.

1. Enter Play Mode.
2. Present one of the three targets to the configured camera.
3. Tap **START**, then use the procedure navigation controls to move through the overhaul.

### Build for Android

1. Connect an Android device with USB debugging enabled, or select a build output folder.
2. In Unity, open **File → Build Settings** and select **Android**.
3. Confirm that `Assets/Scenes/MainARScene.unity` is included in the build.
4. Select **Build And Run** (or **Build** to create an APK/AAB for later installation).
5. Grant camera permission when the app launches, then point the device at a target image.

The application identifier is `com.daras.engineoverhaular`.

## Image targets

The Vuforia database contains three image targets. Their source images are included here:

- `Assets/Editor/Vuforia/ImageTargetTextures/EngineDatabase/FuelFeedPump_scaled.jpg`
- `Assets/Editor/Vuforia/ImageTargetTextures/EngineDatabase/OilPump_scaled.jpg`
- `Assets/Editor/Vuforia/ImageTargetTextures/EngineDatabase/Supercharger_scaled.jpg`

For reliable tracking, use these images at a reasonable physical size, keep them flat and well lit, and avoid glare, blur, or covering detailed areas of the image.

## Project layout

```text
Assets/
├── Scenes/MainARScene.unity             # The only scene included in the build
├── Scripts/
│   ├── Core/                            # Procedure and Vuforia tracking behaviour
│   ├── Components/                      # Tool highlighting behaviour
│   └── UI/                              # Tracking and panel transitions
├── StreamingAssets/Vuforia/             # Image-target database configuration
├── Editor/Vuforia/ImageTargetTextures/  # Target-image source files
└── Materials/Models/                    # 3D tools and supporting assets
Packages/manifest.json                   # Unity package dependencies
ProjectSettings/                         # Unity and Android project settings
```

## Extending a procedure

The three procedure managers (`AssemblyManager`, `FuelPumpAssemblyManager`, and `SuperchargerAssemblyManager`) inherit common navigation and UI logic from `AssemblyProcedureManager`.

To add or alter a training flow:

1. Update the module’s `steps` collection with the learner-facing instruction, tool, and size.
2. Map the corresponding step in `HighlightToolForStep` to its `ToolHighlighter`.
3. Assign any new tool references in the Unity Inspector.
4. Update the matching content under `MainARScene` and test on a device with the relevant image target.

## Notes

- Generated folders such as `Library/`, `Temp/`, and `Logs/` are Unity local artifacts and should not be versioned.
- This repository includes third-party packages and assets that retain their own licenses; see the relevant files in their asset directories (for example, `Assets/QuickOutline-master/QuickOutline-master/License.txt`).
