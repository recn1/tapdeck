[English](../README.md) · [Magyar](README.hu.md) · [Deutsch](README.de.md) · [Español](README.es.md) · [Français](README.fr.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [Polski](README.pl.md) · [Русский](README.ru.md) · [中文](README.zh.md) · [日本語](README.ja.md) · [한국어](README.ko.md)

# TapDeck

**Il tuo telefono è il tuo controller.** TapDeck trasforma il tuo telefono in uno stream deck per il tuo PC — pulsanti grandi per OBS, Discord, TeamSpeak, Streamlabs, vMix e media, nella sua finestra desktop. Nessun configuratore nel browser, nessun indirizzo IP da digitare: scansiona il codice QR e sei associato.

![TapDeck demo](../assets/demo.gif)

## Funzionalità

- **Finestra desktop propria** (Windows, Linux, macOS) — non una scheda del browser
- **Associazione tramite QR** con il telefono (iPhone/Android, aggiungi alla schermata Home per un effetto app a schermo intero)
- **Rileva automaticamente le app di streaming installate**: OBS Studio, Streamlabs Desktop, vMix, XSplit, PRISM, Twitch Studio, TeamSpeak
- **Avvio automatico di OBS** con TapDeck, controllo completo di OBS (stream, registrazione, scene, mute) tramite obs-websocket
- **Streamlabs** controllo stream/registrazione/scene (token API), **vMix** stream/registrazione, **TeamSpeak** mute/deafen/away (ClientQuery)
- **Preset per ogni app**, oppure tutti i 40 pulsanti raggruppati per programma in un unico deck
- **Modifica facile**: aggiungi pulsanti con un modulo, aggiungine molti in una volta, seleziona ed elimina molti in una volta
- **Monitor di sistema**: CPU, RAM, GPU (NVIDIA), rete, disco, uptime — su desktop e telefono
- **6 design**: LuxAuto Gold, Obsidian Neon, Cyber Cyan, Glass Teal, Sunset, Minimal Light
- **12 lingue** con rilevamento automatico: ungherese, inglese, tedesco, spagnolo, francese, portoghese, italiano, polacco, russo, cinese, giapponese, coreano
- I pulsanti si adattano alla finestra; clic destro su un pulsante per modificarlo

## Utilizzo

1. Avvia TapDeck sul tuo PC. OBS si avvia automaticamente se è installato.
2. Scansiona il codice QR con la fotocamera del telefono (stessa rete Wi-Fi). Consenti l'accesso alla rete privata se Windows Firewall lo chiede.
3. In OBS: Strumenti → Impostazioni server WebSocket → attiva. Se hai impostato una password, inseriscila nelle Impostazioni di TapDeck.
4. Discord: aggiungi le scorciatoie una volta (Impostazioni → Scorciatoie): Mute = Ctrl+Shift+M, Deafen = Ctrl+Shift+D, Condividi schermo = Ctrl+Shift+S.
5. TeamSpeak: attiva il plugin ClientQuery e incolla la sua chiave API nelle Impostazioni di TapDeck.
6. Streamlabs: incolla il token API (Impostazioni → Controllo remoto) nelle Impostazioni di TapDeck.

## Compilazione

```bash
dotnet publish TapDeck/TapDeck.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
# linux-x64 / osx-arm64 / osx-x64 work the same way
```

## Crediti e licenza

TapDeck è una reinterpretazione indipendente ispirata a [DroidDeck](https://github.com/ggfto/DroidDeck) di Gabriel Freitas. Rilasciato sotto Apache License 2.0; vedi LICENSE. Nessuna affiliazione con DroidDeck o Elgato.
