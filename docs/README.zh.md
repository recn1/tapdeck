[English](../README.md) · [Magyar](README.hu.md) · [Deutsch](README.de.md) · [Español](README.es.md) · [Français](README.fr.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [Polski](README.pl.md) · [Русский](README.ru.md) · [中文](README.zh.md) · [日本語](README.ja.md) · [한국어](README.ko.md)

# TapDeck

**你的手机就是你的控制器。** TapDeck 能把你的手机变成电脑的直播控制台——在它自己的桌面窗口中，为 OBS、Discord、TeamSpeak、Streamlabs、vMix 和媒体提供大按钮。无需浏览器配置器，无需输入 IP 地址：扫描二维码即可配对。

![TapDeck demo](../assets/demo.gif)

## 功能

- **独立桌面窗口**（Windows、Linux、macOS）——不是浏览器标签页
- **二维码配对**手机（iPhone/Android，添加到主屏幕即可获得全屏应用体验）
- **自动检测已安装的直播应用**：OBS Studio、Streamlabs Desktop、vMix、XSplit、PRISM、Twitch Studio、TeamSpeak
- **OBS 随 TapDeck 自动启动**，通过 obs-websocket 全面控制 OBS（直播、录制、场景、静音）
- **Streamlabs** 直播/录制/场景控制（API 令牌）、**vMix** 直播/录制、**TeamSpeak** 静音/耳机静音/离开（ClientQuery）
- **每个应用都有预设**，或将全部 40 个按钮按程序分组放在一个控制台中
- **轻松编辑**：用表单添加按钮、一次批量添加多个、一次选择并删除多个
- **系统监视器**：CPU、RAM、GPU（NVIDIA）、网络、磁盘、运行时间——桌面和手机上都能看
- **6 种设计**：LuxAuto Gold、Obsidian Neon、Cyber Cyan、Glass Teal、Sunset、Minimal Light
- **12 种语言**，自动检测：匈牙利语、英语、德语、西班牙语、法语、葡萄牙语、意大利语、波兰语、俄语、中文、日语、韩语
- 按钮随窗口大小调整；右键单击按钮即可编辑

## 使用

1. 在电脑上启动 TapDeck。如果已安装 OBS，它会自动启动。
2. 用手机相机扫描二维码（同一 Wi-Fi）。如果 Windows 防火墙询问，请允许专用网络访问。
3. 在 OBS 中：工具 → WebSocket 服务器设置 → 启用。如果设置了密码，请在 TapDeck 设置中输入。
4. Discord：只需添加一次快捷键（设置 → 快捷键）：静音 = Ctrl+Shift+M，耳机静音 = Ctrl+Shift+D，共享屏幕 = Ctrl+Shift+S。
5. TeamSpeak：启用 ClientQuery 插件，并将其 API 密钥粘贴到 TapDeck 设置中。
6. Streamlabs：将 API 令牌（设置 → 远程控制）粘贴到 TapDeck 设置中。

## 构建

```bash
dotnet publish TapDeck/TapDeck.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
# linux-x64 / osx-arm64 / osx-x64 work the same way
```

## 致谢与许可

TapDeck 是受 Gabriel Freitas 的 [DroidDeck](https://github.com/ggfto/DroidDeck) 启发而独立重新构想的作品。采用 Apache License 2.0 发布；见 LICENSE。与 DroidDeck 或 Elgato 无关联。
