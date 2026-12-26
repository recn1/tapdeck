[English](README.md) · [Magyar](docs/README.hu.md) · [Deutsch](docs/README.de.md) · [Español](docs/README.es.md) · [Français](docs/README.fr.md) · [Português](docs/README.pt.md) · [Italiano](docs/README.it.md) · [Polski](docs/README.pl.md) · [Русский](docs/README.ru.md) · [中文](docs/README.zh.md) · [日本語](docs/README.ja.md) · [한국어](docs/README.ko.md)

# TapDeck

**Your phone is your controller.** TapDeck turns your phone into a stream deck for your PC — big buttons for OBS, Discord, TeamSpeak, Streamlabs, vMix and media, in its own desktop window. No browser configurator, no IP addresses to type: scan the QR code and you are paired.

![TapDeck demo](assets/demo.gif)

## Features

- **Own desktop window** (Windows, Linux, macOS) — not a browser tab
- **QR pairing** with your phone (iPhone/Android, add to home screen for a full-screen app feel)
- **Auto-detects installed streaming apps**: OBS Studio, Streamlabs Desktop, vMix, XSplit, PRISM, Twitch Studio, TeamSpeak
- **OBS auto-start** with TapDeck, full OBS control (stream, record, scenes, mute) over obs-websocket
- **Streamlabs** stream/record/scene control (API token), **vMix** stream/record, **TeamSpeak** mute/deafen/away (ClientQuery)
- **Presets for every app**, or all 40 buttons grouped by program in one deck
- **Easy editing**: add buttons with a form, bulk-add many at once, select and delete many at once
- **System monitor**: CPU, RAM, GPU (NVIDIA), network, disk, uptime — on desktop and phone
- **6 designs**: LuxAuto Gold, Obsidian Neon, Cyber Cyan, Glass Teal, Sunset, Minimal Light
- **12 languages** with auto-detection: Hungarian, English, German, Spanish, French, Portuguese, Italian, Polish, Russian, Chinese, Japanese, Korean
- Buttons resize with the window; right-click a button to edit it

## Use

1. Start TapDeck on your PC. OBS starts automatically if installed.
2. Scan the QR code with your phone camera (same Wi-Fi). Allow private-network access if Windows Firewall asks.
3. In OBS: Tools → WebSocket Server Settings → enable. If you set a password, enter it in TapDeck Settings.
4. Discord: add keybinds once (Settings → Keybinds): Mute = Ctrl+Shift+M, Deafen = Ctrl+Shift+D, Share screen = Ctrl+Shift+S.
5. TeamSpeak: enable the ClientQuery plugin and paste its API key into TapDeck Settings.
6. Streamlabs: paste the API token (Settings → Remote Control) into TapDeck Settings.

## Build

```bash
dotnet publish TapDeck/TapDeck.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
# linux-x64 / osx-arm64 / osx-x64 work the same way
```

## Credits & license

TapDeck is an independent reimagining inspired by [DroidDeck](https://github.com/ggfto/DroidDeck) by Gabriel Freitas. Released under the Apache License 2.0; see LICENSE. Not affiliated with DroidDeck or Elgato.

> **Have a spare tablet and only need OBS?** [Stream Deck OBS](https://github.com/recn1/stream-deck-obs) turns any tablet into a free Stream Deck for OBS Studio (Windows + Linux, 12 languages).
