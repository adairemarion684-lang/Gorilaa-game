# Monkey Horror VR — Unity starter

Quest 2/3 VR-only prototype foundation. This repository contains starter scripts, not a finished game or a ready-to-install APK.

## Target setup
- Unity 2022.3 LTS
- Android Build Support (SDK/NDK + OpenJDK)
- OpenXR for Android and Meta Quest support
- XR Interaction Toolkit
- Netcode for GameObjects + Unity Transport
- AI Navigation

## Included
- Gorilla-style hand-push locomotion prototype
- Physics hand follower
- Basic NavMesh monster chase AI
- Local monster spawner
- LAN host/client menu foundation

## Important limitations
- No finished scene, models, audio, animations, UI, or game art is included.
- Multiplayer sample is LAN-only; internet matchmaking requires Unity Relay/Lobby.
- Multiplayer monster replication and server-authoritative AI still need implementation.
- The locomotion script is an experimental starting point and needs in-headset tuning.
- Do not claim this is a completed playable game or APK.

See README_SETUP.txt for setup steps.
