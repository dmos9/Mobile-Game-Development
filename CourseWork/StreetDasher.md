# CMP5402 Mobile Development
## Milestone 1: Game Design Proposal

**Game Title:** Street Dasher  
**Development Engine:** Unity  
**Programming Language:** C#  
**Target Platform:** Android smartphones  
**Game Orientation:** Portrait  
**Genre:** 2D Endless Runner

## 1. Game Concept

Street Dasher is a 2D top-down endless runner inspired by games such as Subway Surfers. The player controls a character navigating through three lanes while avoiding incoming obstacles to achieve the highest possible score.

The character remains near the bottom of the screen while obstacles move towards them, creating the illusion of continuous forward movement. Players can swipe left or right to switch between lanes and avoid collisions. As the game progresses, obstacles appear more frequently and move faster, gradually increasing the difficulty.

The main objective is to survive for as long as possible and beat the player's previous high score. The game includes a main menu, survival-based scoring, a pause and resume system, and a game-over screen displaying the player's final score and saved high score. Players can restart and attempt to achieve a new personal best.

## 2. Target Audience

Street Dasher is aimed at casual mobile gamers aged 10 and above who enjoy fast-paced games that are easy to learn but become more challenging over time.

The game is designed for short play sessions, making it suitable for people who want a quick gaming experience on their phone. Simple swipe controls and clear visual feedback will make the game accessible to new players.

## 3. Target Mobile Platform

The primary target platform for Street Dasher will be Android smartphones. The game will be developed using Unity and C#, with a design focused on touchscreen interaction and portrait orientation.

The interface will use responsive Unity Canvas layouts to accommodate different screen sizes and aspect ratios. Swipe gestures will provide the main gameplay controls, while vibration feedback will be explored to improve player interaction on supported devices.

The game will be tested on a physical Android device to evaluate control responsiveness, interface usability, performance and compatibility. Android has been selected as the target platform because Unity supports building Android applications directly from a Windows development computer once the required Android build tools are installed.

## 4. Core Gameplay Loop

The core gameplay loop will be:

1. The player opens the game and selects Play.
2. The character begins running automatically.
3. The player swipes to move between lanes or jump over obstacles.
4. The player collects coins to increase their score.
5. The game gradually increases in difficulty as the running speed rises.
6. A collision ends the run and displays the final score.
7. The player can restart and attempt to beat their previous high score.

This gameplay loop is intended to be simple, repeatable and suitable for mobile devices.

## 5. Main Features

Street Dasher will aim to include the following features:

- **Automatic running:** The character moves forward without requiring continuous input.
- **Swipe controls:** Players use touchscreen gestures to control movement.
- **Obstacle avoidance:** Obstacles require quick reactions.
- **Collectibles:** Coins reward players and increase their score.
- **Progressive difficulty:** The game becomes faster and more challenging over time.
- **Score system:** The player's score increases during a run.
- **High-score persistence:** The best score is saved locally between sessions.
- **Game states:** The game includes menu, gameplay, pause and game-over states.
- **Mobile-specific feature:** Vibration feedback will be investigated for events such as collisions or coin collection, subject to device support and testing.

## 6. Interface Wireframes

The following wireframes show the planned layout of the main screens. These are initial designs and will be refined during development.

### 6.1 Main Menu

```text
+---------------------------+
|                           |
|        Street Dasher      |
|                           |
|     [ Character Art ]     |
|                           |
|       HIGH SCORE: 0       |
|                           |
|       [ PLAY GAME ]       |
|                           |
|       [ SETTINGS ]        |
|                           |
+---------------------------+
```

The main menu will display the game title, the player's high score and a prominent Play button. A Settings button may provide options such as sound and vibration.

### 6.2 Gameplay Screen

```text
+---------------------------+
| SCORE: 250       [ PAUSE ]|
|                           |
|       [ OBSTACLE ]        |
|                           |
|           [COIN]          |
|                           |
|     [ PLAYER CHARACTER ]  |
|                           |
|             CITY          |
|          BACKGROUND       |
+---------------------------+
```

The gameplay screen will display the current score and a pause button. The character, obstacles and coins will be clearly visible, with enough space for comfortable touchscreen interaction.

### 6.3 Game-Over Screen

```text
+---------------------------+
|                           |
|         GAME OVER         |
|                           |
|       FINAL SCORE: 250    |
|       BEST SCORE: 400     |
|                           |
|        [ TRY AGAIN ]      |
|                           |
|        [ MAIN MENU ]      |
|                           |
+---------------------------+
```

The game-over screen will display the final score and saved high score. The player will be able to restart immediately or return to the main menu.

## 7. Touch-Control Scheme

The game will use touchscreen controls designed for one-handed portrait play.

- **Swipe left:** Move one lane to the left.
- **Swipe right:** Move one lane to the right.
- **Swipe up:** Jump over an obstacle.
- **Tap pause:** Pause the game and display the pause menu.
- **Tap Try Again:** Restart the current run.

Unity's touch-input functionality will be used to detect swipe gestures. Controls will be tested on an Android device to ensure they respond consistently and feel comfortable during gameplay.

## 8. Mobile-Specific Feature

The proposed mobile-specific feature is vibration feedback. The game will investigate using the Android device's supported vibration functionality to provide feedback when the player collides with an obstacle or collects a coin.

This feature is intended to make important gameplay events feel more responsive without requiring the player to look away from the screen.

The implementation will depend on the available Unity functionality and Android device support. If suitable vibration feedback cannot be implemented reliably, an alternative mobile-specific feature will be considered and documented.

## 9. Technical Approach

Unity will be used to develop the game, with C# scripts controlling the main gameplay systems.

The planned technical systems include:

- **Player controller:** Handles swipe input, lane movement and jumping.
- **Obstacle system:** Creates and manages obstacles.
- **Collectible system:** Detects coin collection and updates the score.
- **Score manager:** Tracks the current score and best score.
- **Game manager:** Controls menu, gameplay, pause and game-over states.
- **Save system:** Stores the high score locally using Unity's PlayerPrefs.
- **User interface:** Displays the score, menus and game-state information.
- **GitHub version control:** Tracks development progress and allows work to continue between computers.

Reusable prefabs will be used for objects such as the player, obstacles and coins. The project will be organised into suitable folders for scripts, scenes, prefabs, sprites, audio and other assets.

## 10. Development Plan

The project will be managed through GitHub Issues or a GitHub Project board. Tasks will be prioritised according to their importance to the playable game.

| Priority | Task | Expected outcome |
|---|---|---|
| High | Create Unity project and GitHub repository | Project setup and version control |
| High | Create the player controller | Character movement and swipe input |
| High | Implement obstacles and collisions | Main challenge and failure condition |
| High | Implement scoring and coin collection | Working score system |
| High | Create game states and restart functionality | Complete basic gameplay loop |
| Medium | Build the main menu and gameplay UI | Usable mobile interface |
| Medium | Save the high score | Persistent player progress |
| Medium | Implement and test vibration feedback | Mobile-specific feature |
| Medium | Build and test on an Android device | Device testing and issue identification |
| Low | Improve visuals, audio and difficulty balance | More polished game experience |

Progress will be recorded through meaningful Git commits made throughout development. GitHub Issues or the project board will be updated as tasks are started and completed.
(i will be adding more task as i go, aslo to my project board)
## 11. Testing Strategy

Testing will take place throughout development rather than only at the end.

The following areas will be tested:

- Swipe controls respond correctly to player input.
- The player can avoid obstacles and collect coins.
- Collisions trigger the game-over state.
- The score updates correctly.
- The high score remains saved after closing and reopening the game.
- Pause, resume and restart work correctly.
- The interface remains usable on the target Android screen.
- Performance remains acceptable during gameplay.
- Vibration feedback works as intended on supported hardware.
- The game behaves appropriately when interrupted or returned to from the background.

Issues found during testing will be recorded and prioritised before the release candidate is prepared.

## 12. Project Objectives

The objectives for Street Dasher are to:

1. Develop a playable 2D endless runner using Unity and C#.
2. Implement a complete gameplay loop with controls, obstacles, scoring and restart functionality.
3. Create a clear interface suitable for portrait mobile gameplay.
4. Implement local high-score persistence.
5. Investigate and test a mobile-specific feature.
6. Use GitHub for version control and project management.
7. Build and test the game on a physical Android device and evaluate its usability and performance.

## 13. Assets, References and AI Use

Visual and audio assets will be sourced from appropriately licensed resources. Any external assets used will be recorded with their source and licence information.

AI tools may be used to support learning, investigate technical problems and assist with debugging. Any AI assistance will be declared in accordance with the module's assessment requirements. The design decisions, implementation, testing and evaluation will remain my own work.

## 14. Design Development and Changes

During development, Street Dasher was refined into a top-down three-lane endless runner inspired by the lane-switching mechanics of Subway Surfers. The original design included jumping and coin collection, but I decided to focus on horizontal lane switching and obstacle avoidance because jumping was less practical from a top-down perspective.

The player remains near the bottom of the screen while obstacles move towards them, creating the illusion of continuous forward movement.

For future development, I plan to introduce collectible diamonds that players can earn during gameplay and save between runs. These diamonds could be spent in an in-game shop to purchase abilities for future attempts, such as a shield that protects against one collision, temporary slow motion or a diamond magnet.

This system would introduce a progression mechanic, rewarding players for repeated attempts and giving them additional goals beyond achieving a higher score.
#### Start a run
^
#### Dodge obstacles and collect diamonds
^
#### Game Over — Save diamonds and score
^
#### Visit the shop and purchase abilities
^
#### Start another run with your purchased ability

## 15. Implemented Gameplay Features

The current version of Street Dasher includes several gameplay systems developed using Unity and C#.

- Three-Lane Movement: The player can move between three lanes using keyboard controls in the Unity Editor. Swipe controls have also been implemented for mobile devices.

- Obstacle Spawning: Obstacles spawn randomly across the three lanes and move towards the player, creating the illusion of continuous running.

- Progressive Difficulty: As the player survives longer, obstacles become faster and spawn more frequently, gradually increasing the challenge.

- Collision Detection: Colliding with an obstacle triggers the game-over state and ends the current run.

- Scoring System: The player's score increases based on how long they survive.

- High-Score Saving: Unity's PlayerPrefs system saves the highest score, allowing players to compete against their previous records.

- Game Menus: The game includes a main menu, pause menu and game-over screen, allowing players to start, pause, resume and restart.

- Mobile Controls: Left and right swipe detection has been implemented, although physical Android testing is still required.

These systems form the core gameplay loop of Street Dasher, providing a playable endless-runner experience. Further development will focus on mobile-specific features, testing and the proposed diamond collection and upgrade system.

## 16. Development Environment and Setup

Street Dasher has been developed using Unity 6 (6000.0.58f2) and C#, targeting Android smartphones in portrait orientation. GitHub and GitHub Desktop have been used for version control and managing development across different branches.

The project uses Unity's 2D physics system for collision detection, TextMeshPro and Unity Canvas for the user interface, and PlayerPrefs for saving the player's highest score.

The main gameplay systems are organised into separate C# scripts, including PlayerMovement, ObstacleSpawner, ObstacleMovement, PlayerCollision, GameManager and ScoreManager. This helps keep the different game systems organised and easier to maintain.

Detailed project setup, build and installation instructions can be found in the separate README.md file in the GitHub repository.

## 17. Development Testing and Evidence

Throughout the development of Street Dasher, I have tested the main gameplay systems in the Unity Editor to ensure they function correctly.

### 17.1 Gameplay Testing

| Feature | Test Result |
|---|---|
| Player Movement | Three-lane movement works correctly. |
| Obstacle Spawning | Obstacles spawn randomly and move towards the player. |
| Collision Detection | Collisions trigger the Game Over screen. |
| Scoring and Difficulty | Score increases and obstacles become progressively harder. |
| Game Menus | Play, Pause, Resume and Restart work correctly. |
| High-Score Saving | Highest score is saved and displayed using PlayerPrefs. |

### 17.2 Issues Identified and Fixed

During development, I encountered two main issues:

- **Collision Detection:** Obstacles initially passed through the player without triggering Game Over. I checked the colliders and used Debug.Log to identify and resolve the issue.
- **High-Score Error:** A NullReferenceException occurred in GameManager. After checking and correcting the Inspector references, high-score saving and displaying worked correctly.

### 17.3 Physical Android Testing

Street Dasher was installed and tested on a physical Android device using the Milestone 3 development APK.

Testing confirmed that the game launches correctly in portrait orientation, touchscreen swipes change lanes, obstacles and collision detection work, and the interface displays correctly.

The vibration feedback, pause/resume functionality, automatic application pausing and persistent high-score system also worked successfully.

All nine planned device test cases passed, with no defects identified during these tests.

**Device Model:** [Pixel 10]

**Android Version:** [Android Version 16]

**Build Tested:** v1.0-rc1 — StreetDasher_M3_Development.apk


### 17.4 Evaluation

Testing has confirmed that the main gameplay systems work in the Unity Editor.

## 18. Current Limitations and Future Improvements

Although Street Dasher is playable on Android, there are still improvements I would like to make before the final submission.

### 18.1 Current Limitations

The game's core mechanics are functional, but the visual presentation is still basic. The player is currently represented by a simple triangle, while obstacles use coloured squares. These placeholder shapes allow the gameplay to function but do not fully represent the intended urban theme.

### 18.2 Planned Visual Improvements

- **Player Sprite:** Replace the triangle with a properly designed character sprite.
- **Running Animation:** Add animations to make the character appear to run continuously during gameplay.
- **Obstacle Sprites:** Replace the coloured squares with actual obstacles, such as traffic barriers, bins or other street objects.
- **Environmental Polish:** Improve the road and surrounding environment to match the graffiti-style menu artwork.
- **UI Improvements:** Further polish the buttons, fonts and menu transitions.
- **Visual Feedback:** Add effects for collisions and other gameplay interactions.

### 18.3 Future Gameplay Features

I would also like to introduce collectible diamonds that players can save and spend in an in-game shop. Potential upgrades include a one-use shield and a temporary slow-motion ability.

### 18.4 Development Priorities

My main priority before the final submission is replacing placeholder artwork, implementing character animations and improving the overall presentation of Street Dasher. Once these improvements are complete, I will focus on additional gameplay features and further testing to ensure the game remains stable.
## 19. GitHub Development Evidence

GitHub and GitHub Desktop have been used throughout the development of Street Dasher to manage version control and track progress.

I have made regular commits across multiple development dates and used feature branches, including `feature/mobile-controls` and `feature/obstacle-system`, to organise different gameplay systems.

GitHub Issues and pull requests have been used to track tasks, manage changes and document completed features.

More recent development has focused on implementing vibration feedback, application pause handling and improving the game's user interface.

These practices have helped me organise the development process and maintain a record of the project's progress.

## 20. Assets, References and AI Assistance

Street Dasher has been developed using Unity 6 and C#, with Unity's built-in 2D physics and UI systems.

### AI-Generated Artwork

I used OpenAI's ChatGPT image generation to create graffiti-style artwork inspired by the visual aesthetic of Bomb Rush Cyberfunk.

The artwork was used as a background for the game's menus to improve its visual presentation and establish a more consistent urban theme.

### AI Assistance

ChatGPT was also used to support learning, troubleshoot C# scripts, understand Unity functionality and help organise development documentation.

AI assistance supported the development process, while the game design, integration, testing and project decisions remained my responsibility.

### Asset Acknowledgements

- **AI-generated menu background:** ChatGPT image generation, OpenAI.
- **Game engine:** Unity 6, Unity Technologies.
- **Interface text:** TextMeshPro, Unity Technologies.

Any additional external assets, music, tutorials or adapted code used in the project will be listed with their sources and applicable licences.

## 21. Milestone 3 Release Candidate

Street Dasher has been prepared as an Android development build for Milestone 3 using Unity 6 (6000.0.58f2).

The game includes three-lane movement, obstacle avoidance, increasing difficulty, scoring, collision detection, high-score persistence and functional game menus.

Additional development has included Android vibration feedback, application focus handling and graffiti-style UI backgrounds.

### Android Build

- **Platform:** Android
- **Orientation:** Portrait
- **Build Type:** Development APK
- **Build File:** `StreetDasher_M3_Development.apk`
- **Build Result:** Successful

### Remaining Testing

The APK has been generated successfully but has not yet been tested on a physical Android device.

Touchscreen controls, vibration feedback, application pause behaviour and overall mobile playability still require verification.

### Release Information

The release candidate will be uploaded to GitHub with a version tag and documented known limitations.

Further testing and improvements will be carried out before the final submission in January 2027.
