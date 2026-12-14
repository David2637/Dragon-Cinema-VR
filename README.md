# Dragon Cinema VR

Unity project for a standalone Meta Quest cinema app targeting Quest 2, Quest 3, Quest 3S and Quest Pro.

## What is in this first GitHub build
- Procedurally generated main menu and two playable scenes (AR Cinema and Virtual Cinema).
- Virtual auditorium generated from Unity primitives: giant screen, red seating, aisle lights and dark walls.
- AR scene designed for passthrough with a floating screen and in-world controls.
- Playback controls wired to Unity VideoPlayer (bring your own legally obtained video files).
- Android ARM64 build configuration and GitHub Actions APK workflow.

## Important passthrough note
The project contains a passthrough integration adapter. Meta's passthrough runtime is proprietary and must be supplied by the compatible Meta XR SDK. Import the Meta XR Core/All-in-One SDK version supported by your Unity version, add its passthrough layer to the camera rig, and assign it to the adapter in the Inspector. Without that SDK integration, AR Cinema will display a setup notice rather than claim to provide live passthrough.

## Build
1. Open this repository as a Unity project using Unity 2022.3 LTS.
2. Let Package Manager resolve packages.
3. Install the compatible Meta XR SDK and configure its Quest/OpenXR settings.
4. Open **Tools > Dragon Cinema VR > Generate Scenes** once (also runs automatically during CI).
5. Add your Unity license as a GitHub Actions repository secret named `UNITY_LICENSE`. Use the license activation file/XML accepted by GameCI.
6. Push to `main` or run **Actions > Build Dragon Cinema VR APK**.
7. Download the `DragonCinemaVR-Android-APK` artifact from the successful workflow run.

## Current scope
This is the initial complete source project and automated build pipeline. The APK is only produced after a successful licensed Unity build. Real passthrough requires the Meta XR SDK integration described above, and on-device testing is still required before release. No films or streaming-service content are bundled.
