[English](../README.md) · [Magyar](README.hu.md) · [Deutsch](README.de.md) · [Español](README.es.md) · [Français](README.fr.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [Polski](README.pl.md) · [Русский](README.ru.md) · [中文](README.zh.md) · [日本語](README.ja.md) · [한국어](README.ko.md)

# TapDeck

**Twój telefon to twój kontroler.** TapDeck zamienia twój telefon w stream deck do twojego PC — duże przyciski do OBS, Discord, TeamSpeak, Streamlabs, vMix i multimediów, we własnym oknie pulpitu. Bez konfiguratora w przeglądarce, bez wpisywania adresów IP: zeskanuj kod QR i jesteś sparowany.

![TapDeck demo](../assets/demo.gif)

## Funkcje

- **Własne okno pulpitu** (Windows, Linux, macOS) — nie karta przeglądarki
- **Parowanie przez QR** z telefonem (iPhone/Android, dodaj do ekranu głównego, aby uzyskać efekt aplikacji na cały ekran)
- **Automatycznie wykrywa zainstalowane aplikacje do streamingu**: OBS Studio, Streamlabs Desktop, vMix, XSplit, PRISM, Twitch Studio, TeamSpeak
- **Automatyczny start OBS** wraz z TapDeck, pełna kontrola OBS (stream, nagrywanie, sceny, wyciszenie) przez obs-websocket
- **Streamlabs** kontrola streamu/nagrywania/scen (token API), **vMix** stream/nagrywanie, **TeamSpeak** wyciszenie/ogłuszenie/nieobecność (ClientQuery)
- **Presety dla każdej aplikacji** albo wszystkie 40 przycisków pogrupowanych według programu w jednym decku
- **Łatwa edycja**: dodawaj przyciski za pomocą formularza, dodawaj wiele naraz, zaznaczaj i usuwaj wiele naraz
- **Monitor systemu**: CPU, RAM, GPU (NVIDIA), sieć, dysk, czas działania — na PC i telefonie
- **6 wyglądów**: LuxAuto Gold, Obsidian Neon, Cyber Cyan, Glass Teal, Sunset, Minimal Light
- **12 języków** z automatycznym wykrywaniem: węgierski, angielski, niemiecki, hiszpański, francuski, portugalski, włoski, polski, rosyjski, chiński, japoński, koreański
- Przyciski dopasowują się do okna; kliknij przycisk prawym przyciskiem myszy, aby go edytować

## Użycie

1. Uruchom TapDeck na swoim PC. OBS uruchomi się automatycznie, jeśli jest zainstalowany.
2. Zeskanuj kod QR aparatem telefonu (ta sama sieć Wi-Fi). Zezwól na dostęp do sieci prywatnej, jeśli zapora Windows zapyta.
3. W OBS: Narzędzia → Ustawienia serwera WebSocket → włącz. Jeśli ustawiłeś hasło, wpisz je w Ustawieniach TapDeck.
4. Discord: dodaj skróty raz (Ustawienia → Skróty klawiszowe): Wyciszenie = Ctrl+Shift+M, Ogłuszenie = Ctrl+Shift+D, Udostępnianie ekranu = Ctrl+Shift+S.
5. TeamSpeak: włącz wtyczkę ClientQuery i wklej jej klucz API w Ustawieniach TapDeck.
6. Streamlabs: wklej token API (Ustawienia → Zdalne sterowanie) w Ustawieniach TapDeck.

## Budowanie

```bash
dotnet publish TapDeck/TapDeck.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
# linux-x64 / osx-arm64 / osx-x64 work the same way
```

## Podziękowania i licencja

TapDeck to niezależna reinterpretacja inspirowana [DroidDeck](https://github.com/ggfto/DroidDeck) autorstwa Gabriela Freitasa. Wydany na licencji Apache License 2.0; zobacz LICENSE. Brak powiązania z DroidDeck ani Elgato.
