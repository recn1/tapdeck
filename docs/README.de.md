[English](../README.md) · [Magyar](README.hu.md) · [Deutsch](README.de.md) · [Español](README.es.md) · [Français](README.fr.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [Polski](README.pl.md) · [Русский](README.ru.md) · [中文](README.zh.md) · [日本語](README.ja.md) · [한국어](README.ko.md)

# TapDeck

**Dein Telefon ist dein Controller.** TapDeck macht dein Telefon zu einem Stream Deck für deinen PC — große Tasten für OBS, Discord, TeamSpeak, Streamlabs, vMix und Medien, in einem eigenen Desktop-Fenster. Kein Konfigurator im Browser, keine IP-Adressen zum Eintippen: QR-Code scannen und schon bist du verbunden.

![TapDeck demo](../assets/demo.gif)

## Funktionen

- **Eigenes Desktop-Fenster** (Windows, Linux, macOS) — kein Browser-Tab
- **QR-Kopplung** mit deinem Telefon (iPhone/Android, zum Startbildschirm hinzufügen für ein Vollbild-App-Gefühl)
- **Erkennt installierte Streaming-Apps automatisch**: OBS Studio, Streamlabs Desktop, vMix, XSplit, PRISM, Twitch Studio, TeamSpeak
- **OBS-Autostart** mit TapDeck, volle OBS-Steuerung (Stream, Aufnahme, Szenen, Stummschaltung) über obs-websocket
- **Streamlabs** Stream-/Aufnahme-/Szenensteuerung (API-Token), **vMix** Stream/Aufnahme, **TeamSpeak** Stummschalten/Taubschalten/Abwesend (ClientQuery)
- **Vorlagen für jede App** oder alle 40 Tasten nach Programm gruppiert in einem Deck
- **Einfache Bearbeitung**: Tasten per Formular hinzufügen, viele auf einmal hinzufügen, viele auf einmal auswählen und löschen
- **Systemmonitor**: CPU, RAM, GPU (NVIDIA), Netzwerk, Festplatte, Laufzeit — auf dem Desktop und dem Telefon
- **6 Designs**: LuxAuto Gold, Obsidian Neon, Cyber Cyan, Glass Teal, Sunset, Minimal Light
- **12 Sprachen** mit automatischer Erkennung: Ungarisch, Englisch, Deutsch, Spanisch, Französisch, Portugiesisch, Italienisch, Polnisch, Russisch, Chinesisch, Japanisch, Koreanisch
- Tasten passen sich der Fenstergröße an; Rechtsklick zum Bearbeiten

## Verwendung

1. Starte TapDeck auf deinem PC. OBS startet automatisch, wenn es installiert ist.
2. Scanne den QR-Code mit deiner Handykamera (gleiches WLAN). Erlaube den Zugriff auf private Netzwerke, wenn die Windows-Firewall fragt.
3. In OBS: Werkzeuge → WebSocket-Servereinstellungen → aktivieren. Wenn du ein Passwort gesetzt hast, trage es in den TapDeck-Einstellungen ein.
4. Discord: Lege einmalig Tastenkombinationen fest (Einstellungen → Tastenkombinationen): Stummschalten = Strg+Umschalt+M, Taubschalten = Strg+Umschalt+D, Bildschirm teilen = Strg+Umschalt+S.
5. TeamSpeak: Aktiviere das ClientQuery-Plugin und füge seinen API-Schlüssel in den TapDeck-Einstellungen ein.
6. Streamlabs: Füge das API-Token (Einstellungen → Fernsteuerung) in den TapDeck-Einstellungen ein.

## Erstellen

```bash
dotnet publish TapDeck/TapDeck.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
# linux-x64 / osx-arm64 / osx-x64 work the same way
```

## Danksagung & Lizenz

TapDeck ist eine unabhängige Neuinterpretation, inspiriert von [DroidDeck](https://github.com/ggfto/DroidDeck) von Gabriel Freitas. Veröffentlicht unter der Apache License 2.0; siehe LICENSE. Keine Verbindung zu DroidDeck oder Elgato.
