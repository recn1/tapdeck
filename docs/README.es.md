[English](../README.md) · [Magyar](README.hu.md) · [Deutsch](README.de.md) · [Español](README.es.md) · [Français](README.fr.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [Polski](README.pl.md) · [Русский](README.ru.md) · [中文](README.zh.md) · [日本語](README.ja.md) · [한국어](README.ko.md)

# TapDeck

**Tu teléfono es tu mando.** TapDeck convierte tu teléfono en un stream deck para tu PC: botones grandes para OBS, Discord, TeamSpeak, Streamlabs, vMix y multimedia, en su propia ventana de escritorio. Sin configurador en el navegador, sin direcciones IP que escribir: escanea el código QR y ya estás emparejado.

![TapDeck demo](../assets/demo.gif)

## Funciones

- **Ventana de escritorio propia** (Windows, Linux, macOS), no una pestaña del navegador
- **Emparejamiento por QR** con tu teléfono (iPhone/Android, añádelo a la pantalla de inicio para una experiencia de app a pantalla completa)
- **Detecta automáticamente las apps de streaming instaladas**: OBS Studio, Streamlabs Desktop, vMix, XSplit, PRISM, Twitch Studio, TeamSpeak
- **Inicio automático de OBS** con TapDeck, control completo de OBS (directo, grabación, escenas, silencio) mediante obs-websocket
- **Streamlabs**: control de directo/grabación/escenas (token API), **vMix**: directo/grabación, **TeamSpeak**: silencio/ensordecer/ausente (ClientQuery)
- **Preajustes para cada app**, o los 40 botones agrupados por programa en un solo panel
- **Edición fácil**: añade botones con un formulario, añade muchos a la vez, selecciona y borra muchos a la vez
- **Monitor del sistema**: CPU, RAM, GPU (NVIDIA), red, disco, tiempo de actividad, en el escritorio y en el teléfono
- **6 diseños**: LuxAuto Gold, Obsidian Neon, Cyber Cyan, Glass Teal, Sunset, Minimal Light
- **12 idiomas** con detección automática: húngaro, inglés, alemán, español, francés, portugués, italiano, polaco, ruso, chino, japonés, coreano
- Los botones se adaptan al tamaño de la ventana; clic derecho para editarlos

## Uso

1. Inicia TapDeck en tu PC. OBS se inicia automáticamente si está instalado.
2. Escanea el código QR con la cámara de tu teléfono (misma Wi-Fi). Permite el acceso a redes privadas si el Firewall de Windows lo pregunta.
3. En OBS: Herramientas → Ajustes del servidor WebSocket → activar. Si pusiste una contraseña, escríbela en los Ajustes de TapDeck.
4. Discord: añade los atajos una vez (Ajustes → Atajos de teclado): Silencio = Ctrl+Shift+M, Ensordecer = Ctrl+Shift+D, Compartir pantalla = Ctrl+Shift+S.
5. TeamSpeak: activa el plugin ClientQuery y pega su clave API en los Ajustes de TapDeck.
6. Streamlabs: pega el token API (Ajustes → Control remoto) en los Ajustes de TapDeck.

## Compilación

```bash
dotnet publish TapDeck/TapDeck.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
# linux-x64 / osx-arm64 / osx-x64 work the same way
```

## Créditos y licencia

TapDeck es una reinterpretación independiente inspirada en [DroidDeck](https://github.com/ggfto/DroidDeck) de Gabriel Freitas. Publicado bajo la Apache License 2.0; consulta LICENSE. Sin afiliación con DroidDeck ni Elgato.
