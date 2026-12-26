[English](../README.md) · [Magyar](README.hu.md) · [Deutsch](README.de.md) · [Español](README.es.md) · [Français](README.fr.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [Polski](README.pl.md) · [Русский](README.ru.md) · [中文](README.zh.md) · [日本語](README.ja.md) · [한국어](README.ko.md)

# TapDeck

**O teu telemóvel é o teu comando.** O TapDeck transforma o teu telemóvel num stream deck para o teu PC — botões grandes para OBS, Discord, TeamSpeak, Streamlabs, vMix e multimédia, na sua própria janela de ambiente de trabalho. Sem configurador no navegador, sem endereços IP para escrever: lê o código QR e estás emparelhado.

![TapDeck demo](../assets/demo.gif)

## Funcionalidades

- **Janela própria no ambiente de trabalho** (Windows, Linux, macOS) — não é um separador do navegador
- **Emparelhamento por QR** com o telemóvel (iPhone/Android, adiciona ao ecrã principal para uma sensação de app em ecrã inteiro)
- **Deteta automaticamente as apps de streaming instaladas**: OBS Studio, Streamlabs Desktop, vMix, XSplit, PRISM, Twitch Studio, TeamSpeak
- **Arranque automático do OBS** com o TapDeck, controlo total do OBS (transmissão, gravação, cenas, silêncio) através de obs-websocket
- **Streamlabs** controlo de transmissão/gravação/cenas (token de API), **vMix** transmissão/gravação, **TeamSpeak** silêncio/ensurdecer/ausente (ClientQuery)
- **Predefinições para cada app**, ou os 40 botões agrupados por programa num só deck
- **Edição fácil**: adiciona botões com um formulário, adiciona muitos de uma vez, seleciona e apaga muitos de uma vez
- **Monitor do sistema**: CPU, RAM, GPU (NVIDIA), rede, disco, tempo de atividade — no PC e no telemóvel
- **6 designs**: LuxAuto Gold, Obsidian Neon, Cyber Cyan, Glass Teal, Sunset, Minimal Light
- **12 idiomas** com deteção automática: húngaro, inglês, alemão, espanhol, francês, português, italiano, polaco, russo, chinês, japonês, coreano
- Os botões ajustam-se ao tamanho da janela; clica com o botão direito num botão para o editar

## Utilização

1. Inicia o TapDeck no teu PC. O OBS arranca automaticamente se estiver instalado.
2. Lê o código QR com a câmara do telemóvel (mesma rede Wi-Fi). Permite o acesso à rede privada se a Firewall do Windows perguntar.
3. No OBS: Ferramentas → Definições do servidor WebSocket → ativar. Se definiste uma palavra-passe, escreve-a nas Definições do TapDeck.
4. Discord: adiciona os atalhos uma vez (Definições → Atalhos): Silêncio = Ctrl+Shift+M, Ensurdecer = Ctrl+Shift+D, Partilhar ecrã = Ctrl+Shift+S.
5. TeamSpeak: ativa o plugin ClientQuery e cola a sua chave de API nas Definições do TapDeck.
6. Streamlabs: cola o token de API (Definições → Controlo remoto) nas Definições do TapDeck.

## Compilar

```bash
dotnet publish TapDeck/TapDeck.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
# linux-x64 / osx-arm64 / osx-x64 work the same way
```

## Créditos e licença

O TapDeck é uma recriação independente inspirada no [DroidDeck](https://github.com/ggfto/DroidDeck) de Gabriel Freitas. Publicado sob a Apache License 2.0; vê LICENSE. Sem afiliação com o DroidDeck ou a Elgato.
