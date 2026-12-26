[English](../README.md) · [Magyar](README.hu.md) · [Deutsch](README.de.md) · [Español](README.es.md) · [Français](README.fr.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [Polski](README.pl.md) · [Русский](README.ru.md) · [中文](README.zh.md) · [日本語](README.ja.md) · [한국어](README.ko.md)

# TapDeck

**A telefonod a vezérlőd.** A TapDeck stream deckké alakítja a telefonodat a PC-dhez — nagy gombok az OBS, Discord, TeamSpeak, Streamlabs, vMix és média vezérléséhez, saját asztali ablakban. Nincs böngészős beállítófelület, nincs begépelendő IP-cím: olvasd be a QR kódot, és párosítva vagytok.

![TapDeck demo](../assets/demo.gif)

## Funkciók

- **Saját asztali ablak** (Windows, Linux, macOS) — nem böngészőfül
- **QR párosítás** a telefonoddal (iPhone/Android, add hozzá a Főképernyőhöz a teljes képernyős appélményért)
- **Automatikusan felismeri a telepített stream programokat**: OBS Studio, Streamlabs Desktop, vMix, XSplit, PRISM, Twitch Studio, TeamSpeak
- **OBS automatikus indítás** a TapDeckkel együtt, teljes OBS vezérlés (élő adás, felvétel, jelenetek, némítás) obs-websocketen keresztül
- **Streamlabs** élő adás/felvétel/jelenet vezérlés (API token), **vMix** élő adás/felvétel, **TeamSpeak** némítás/süketítés/távol vagyok (ClientQuery)
- **Készletek minden programhoz**, vagy mind a 40 gomb programonként csoportosítva egy felületen
- **Egyszerű szerkesztés**: gomb hozzáadása űrlappal, több gomb egyszerre, kijelölés és törlés több egyszerre
- **Rendszerfigyelő**: processzor, memória, videokártya (NVIDIA), hálózat, lemez, üzemidő — asztali gépen és telefonon
- **6 design**: LuxAuto Gold, Obsidian Neon, Cyber Cyan, Glass Teal, Sunset, Minimal Light
- **12 nyelv** automatikus felismeréssel: magyar, angol, német, spanyol, francia, portugál, olasz, lengyel, orosz, kínai, japán, koreai
- A gombok igazodnak az ablak méretéhez; jobb klikkel szerkeszthetők

## Használat

1. Indítsd el a TapDecket a PC-den. Az OBS automatikusan elindul, ha telepítve van.
2. Olvasd be a QR kódot a telefonod kamerájával (ugyanaz a Wi-Fi). Ha a Windows tűzfal kérdez, engedélyezd a privát hálózatot.
3. OBS-ben: Eszközök → WebSocket szerver beállítások → engedélyezés. Ha jelszót állítottál be, írd be a TapDeck Beállításokba.
4. Discord: egyszer állítsd be a gyorsbillentyűket (Beállítások → Gyorsbillentyűk): Némítás = Ctrl+Shift+M, Süketítés = Ctrl+Shift+D, Képernyő megosztás = Ctrl+Shift+S.
5. TeamSpeak: kapcsold be a ClientQuery plugint, és másold az API kulcsot a TapDeck Beállításokba.
6. Streamlabs: másold az API tokent (Beállítások → Távoli vezérlés) a TapDeck Beállításokba.

## Fordítás

```bash
dotnet publish TapDeck/TapDeck.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
# linux-x64 / osx-arm64 / osx-x64 work the same way
```

## Köszönet és licenc

A TapDeck önálló újragondolás, amelyet a Gabriel Freitas által készített [DroidDeck](https://github.com/ggfto/DroidDeck) ihletett. Apache License 2.0 alatt jelent meg; lásd a LICENSE fájlt. Nem áll kapcsolatban a DroidDeckkal vagy az Elgatoval.
