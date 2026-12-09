# Mobile-Game-Development
# Street Dasher

## About the Game

Street Dasher is a 2D top-down endless runner developed using Unity and C# for Android smartphones.

Players switch between three lanes to avoid incoming obstacles and survive for as long as possible. As the game progresses, obstacles move faster and spawn more frequently.

The objective is to achieve the highest possible score.

## Game Features

- Three-lane player movement
- Random obstacle spawning
- Increasing difficulty
- Collision detection and game-over system
- Survival-based scoring
- Persistent high-score saving
- Main menu, pause, resume and restart functionality
- Touchscreen swipe controls implemented for Android

## Development Environment

- **Unity Version:** 6000.0.58f2
- **Programming Language:** C#
- **Target Platform:** Android
- **Orientation:** Portrait
- **UI:** Unity Canvas and TextMeshPro
- **Physics:** Unity 2D Physics
- **Data Saving:** PlayerPrefs
- **Version Control:** Git and GitHub

## How to Open the Unity Project

1. Clone or download this GitHub repository.
2. Open Unity Hub.
3. Select **Add Project**.
4. Navigate to `CourseWork/StreetDasher`.
5. Open the project using Unity 6000.0.58f2.
6. Allow Unity to import the project and required packages.
7. Open `Assets/Scenes/SampleScene.unity`.
8. Press Play to run the game in the Unity Editor.

## Controls

### Unity Editor

- A / Left Arrow — Move one lane left.
- D / Right Arrow — Move one lane right.
- On-screen buttons — Play, Pause, Resume and Restart.

### Android

- Swipe left — Move one lane left.
- Swipe right — Move one lane right.
- Tap on-screen buttons to navigate menus.

Android touchscreen controls have been implemented but have not yet been verified on a physical device.

## How to Build for Android

1. Open Unity Hub and ensure Android Build Support, Android SDK, NDK and OpenJDK are installed.
2. Open Street Dasher in Unity.
3. Navigate to **File → Build Profiles**.
4. Select Android as the target platform.
5. Confirm the game is configured for portrait orientation.
6. Ensure `SampleScene` is included in the build's scene list.
7. Select **Build** to generate the APK.

## How to Install on Android

1. Transfer the generated APK to a compatible Android device.
2. Open the APK using the device's file manager.
3. Allow installation from the selected source if prompted.
4. Install Street Dasher.
5. Launch the game.

## Testing Status

The following systems have been tested in the Unity Editor:

- Keyboard movement and lane switching
- Obstacle spawning and movement
- Collision detection
- Scoring and increasing difficulty
- Main menu, pause and restart
- Persistent high-score saving

Physical Android device testing is still pending.

## Known Limitations

- Android swipe controls require physical-device verification.
- Mobile-specific vibration feedback is not yet complete.
- Mobile application focus handling requires further testing.
- Interface scaling needs verification across different screen sizes.
- Additional gameplay balancing and visual polish are planned.

## Assets and Acknowledgements

The prototype uses Unity's built-in 2D systems and TextMeshPro.

Third-party assets, tutorials, packages and adapted code must be credited with their sources and licences where applicable.

See `CourseWork/StreetDasher/StreetDasher.md` for the detailed design and development documentation.

## Release Information

**Milestone 3 Release Candidate:** In development.

The tested Android build and corresponding GitHub version tag or release will be added when the release candidate is ready.

