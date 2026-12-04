# PlayMusic Receiver — corrected launch build

This revision moves WPF resources before the UI that uses them and publishes as a self-contained Windows x64 application, so a separate .NET Desktop Runtime should not be required.

## Build
1. Upload all repository files to GitHub.
2. Open Actions and run **Build PlayMusic Receiver**.
3. Download `PlayMusicReceiver-Windows-x64` and extract it.
4. Double-click `PlayMusicReceiver.exe`.

## Included
- Car-stereo-style Now Playing screen
- Bluetooth device discovery and pairing request UI
- Song title, artist, and album text from a compatible Windows media session
- Playback controls for a compatible Windows media session

## Important limitation
This is not yet a complete Bluetooth A2DP Sink receiver. Device discovery and pairing do not by themselves make this app receive phone audio. A2DP Sink and AVRCP receiver integration remain separate engineering work. Album artwork rendering also remains to be implemented.
