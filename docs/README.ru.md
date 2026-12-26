[English](../README.md) · [Magyar](README.hu.md) · [Deutsch](README.de.md) · [Español](README.es.md) · [Français](README.fr.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [Polski](README.pl.md) · [Русский](README.ru.md) · [中文](README.zh.md) · [日本語](README.ja.md) · [한국어](README.ko.md)

# TapDeck

**Ваш телефон — ваш контроллер.** TapDeck превращает ваш телефон в стрим-дек для вашего ПК — большие кнопки для OBS, Discord, TeamSpeak, Streamlabs, vMix и медиа в собственном окне на рабочем столе. Никакого конфигуратора в браузере, никаких IP-адресов: отсканируйте QR-код — и вы подключены.

![TapDeck demo](../assets/demo.gif)

## Возможности

- **Собственное окно на рабочем столе** (Windows, Linux, macOS) — не вкладка браузера
- **Подключение по QR** с телефоном (iPhone/Android, добавьте на главный экран для эффекта приложения на весь экран)
- **Автоматически определяет установленные стриминговые приложения**: OBS Studio, Streamlabs Desktop, vMix, XSplit, PRISM, Twitch Studio, TeamSpeak
- **Автозапуск OBS** вместе с TapDeck, полное управление OBS (стрим, запись, сцены, мьют) через obs-websocket
- **Streamlabs** управление стримом/записью/сценами (API-токен), **vMix** стрим/запись, **TeamSpeak** мьют/дефен/отошёл (ClientQuery)
- **Пресеты для каждого приложения** или все 40 кнопок, сгруппированные по программам, в одном деке
- **Лёгкое редактирование**: добавляйте кнопки через форму, добавляйте много сразу, выделяйте и удаляйте много сразу
- **Системный монитор**: CPU, RAM, GPU (NVIDIA), сеть, диск, аптайм — на ПК и телефоне
- **6 дизайнов**: LuxAuto Gold, Obsidian Neon, Cyber Cyan, Glass Teal, Sunset, Minimal Light
- **12 языков** с автоопределением: венгерский, английский, немецкий, испанский, французский, португальский, итальянский, польский, русский, китайский, японский, корейский
- Кнопки подстраиваются под размер окна; правый клик по кнопке — редактирование

## Использование

1. Запустите TapDeck на ПК. OBS запустится автоматически, если установлен.
2. Отсканируйте QR-код камерой телефона (та же сеть Wi-Fi). Разрешите доступ к частной сети, если брандмауэр Windows спросит.
3. В OBS: Инструменты → Настройки сервера WebSocket → включить. Если задан пароль, введите его в настройках TapDeck.
4. Discord: один раз добавьте сочетания клавиш (Настройки → Горячие клавиши): Мьют = Ctrl+Shift+M, Дефен = Ctrl+Shift+D, Демонстрация экрана = Ctrl+Shift+S.
5. TeamSpeak: включите плагин ClientQuery и вставьте его API-ключ в настройки TapDeck.
6. Streamlabs: вставьте API-токен (Настройки → Удалённое управление) в настройки TapDeck.

## Сборка

```bash
dotnet publish TapDeck/TapDeck.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
# linux-x64 / osx-arm64 / osx-x64 work the same way
```

## Благодарности и лицензия

TapDeck — независимое переосмысление, вдохновлённое [DroidDeck](https://github.com/ggfto/DroidDeck) Габриэля Фрейтаса. Распространяется по лицензии Apache License 2.0; см. LICENSE. Не связано с DroidDeck или Elgato.
