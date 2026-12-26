[English](../README.md) · [Magyar](README.hu.md) · [Deutsch](README.de.md) · [Español](README.es.md) · [Français](README.fr.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [Polski](README.pl.md) · [Русский](README.ru.md) · [中文](README.zh.md) · [日本語](README.ja.md) · [한국어](README.ko.md)

# TapDeck

**Ton téléphone est ta télécommande.** TapDeck transforme ton téléphone en stream deck pour ton PC — de grands boutons pour OBS, Discord, TeamSpeak, Streamlabs, vMix et les médias, dans sa propre fenêtre de bureau. Pas de configurateur dans le navigateur, pas d'adresses IP à taper : scanne le code QR et tu es appairé.

![TapDeck demo](../assets/demo.gif)

## Fonctionnalités

- **Fenêtre de bureau propre** (Windows, Linux, macOS) — pas un onglet de navigateur
- **Appairage par QR** avec ton téléphone (iPhone/Android, ajoute-le à l'écran d'accueil pour une expérience d'app plein écran)
- **Détecte automatiquement les applications de streaming installées** : OBS Studio, Streamlabs Desktop, vMix, XSplit, PRISM, Twitch Studio, TeamSpeak
- **Démarrage automatique d'OBS** avec TapDeck, contrôle complet d'OBS (direct, enregistrement, scènes, muet) via obs-websocket
- **Streamlabs** contrôle direct/enregistrement/scènes (jeton API), **vMix** direct/enregistrement, **TeamSpeak** muet/sourd/absent (ClientQuery)
- **Préréglages pour chaque application**, ou les 40 boutons regroupés par programme dans un seul panneau
- **Édition facile** : ajoute des boutons avec un formulaire, ajoutes-en plusieurs à la fois, sélectionne et supprime-en plusieurs à la fois
- **Moniteur système** : CPU, RAM, GPU (NVIDIA), réseau, disque, temps de fonctionnement — sur le bureau et le téléphone
- **6 designs** : LuxAuto Gold, Obsidian Neon, Cyber Cyan, Glass Teal, Sunset, Minimal Light
- **12 langues** avec détection automatique : hongrois, anglais, allemand, espagnol, français, portugais, italien, polonais, russe, chinois, japonais, coréen
- Les boutons s'adaptent à la taille de la fenêtre ; clic droit pour les modifier

## Utilisation

1. Lance TapDeck sur ton PC. OBS démarre automatiquement s'il est installé.
2. Scanne le code QR avec l'appareil photo de ton téléphone (même Wi-Fi). Autorise l'accès au réseau privé si le pare-feu Windows le demande.
3. Dans OBS : Outils → Paramètres du serveur WebSocket → activer. Si tu as défini un mot de passe, saisis-le dans les Paramètres de TapDeck.
4. Discord : ajoute les raccourcis une fois (Paramètres → Raccourcis clavier) : Muet = Ctrl+Maj+M, Sourd = Ctrl+Maj+D, Partager l'écran = Ctrl+Maj+S.
5. TeamSpeak : active le plugin ClientQuery et colle sa clé API dans les Paramètres de TapDeck.
6. Streamlabs : colle le jeton API (Paramètres → Contrôle à distance) dans les Paramètres de TapDeck.

## Compilation

```bash
dotnet publish TapDeck/TapDeck.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
# linux-x64 / osx-arm64 / osx-x64 work the same way
```

## Crédits et licence

TapDeck est une réinterprétation indépendante inspirée par [DroidDeck](https://github.com/ggfto/DroidDeck) de Gabriel Freitas. Publié sous Apache License 2.0 ; voir LICENSE. Aucune affiliation avec DroidDeck ou Elgato.
