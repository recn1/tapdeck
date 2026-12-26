[English](../README.md) · [Magyar](README.hu.md) · [Deutsch](README.de.md) · [Español](README.es.md) · [Français](README.fr.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [Polski](README.pl.md) · [Русский](README.ru.md) · [中文](README.zh.md) · [日本語](README.ja.md) · [한국어](README.ko.md)

# TapDeck

**휴대폰이 컨트롤러가 됩니다.** TapDeck는 휴대폰을 PC용 스트림 덱으로 바꿔 줍니다. 전용 데스크톱 창에 OBS, Discord, TeamSpeak, Streamlabs, vMix, 미디어용 큰 버튼이 표시됩니다. 브라우저 설정 화면도, IP 주소 입력도 필요 없습니다. QR 코드를 스캔하면 페어링이 완료됩니다.

![TapDeck demo](../assets/demo.gif)

## 기능

- **전용 데스크톱 창** (Windows, Linux, macOS) — 브라우저 탭이 아닙니다
- 휴대폰과 **QR 페어링** (iPhone/Android, 홈 화면에 추가하면 전체 화면 앱처럼 사용 가능)
- **설치된 스트리밍 앱 자동 감지**: OBS Studio, Streamlabs Desktop, vMix, XSplit, PRISM, Twitch Studio, TeamSpeak
- TapDeck와 함께 **OBS 자동 시작**, obs-websocket를 통한 OBS 완전 제어(방송, 녹화, 장면, 음소거)
- **Streamlabs** 방송/녹화/장면 제어(API 토큰), **vMix** 방송/녹화, **TeamSpeak** 음소거/헤드셋 음소거/자리 비움(ClientQuery)
- **모든 앱용 프리셋**, 또는 40개 버튼 전체를 프로그램별로 그룹화한 하나의 덱
- **쉬운 편집**: 양식으로 버튼 추가, 한 번에 여러 개 추가, 한 번에 선택해 삭제
- **시스템 모니터**: CPU, RAM, GPU(NVIDIA), 네트워크, 디스크, 가동 시간 — 데스크톱과 휴대폰 모두에서
- **6가지 디자인**: LuxAuto Gold, Obsidian Neon, Cyber Cyan, Glass Teal, Sunset, Minimal Light
- 자동 감지 **12개 언어**: 헝가리어, 영어, 독일어, 스페인어, 프랑스어, 포르투갈어, 이탈리아어, 폴란드어, 러시아어, 중국어, 일본어, 한국어
- 버튼은 창 크기에 맞춰 조절됩니다. 버튼을 마우스 오른쪽 버튼으로 클릭하면 편집할 수 있습니다

## 사용법

1. PC에서 TapDeck를 시작하세요. OBS가 설치되어 있으면 자동으로 시작됩니다.
2. 휴대폰 카메라로 QR 코드를 스캔하세요(같은 Wi-Fi). Windows 방화벽이 묻는 경우 개인 네트워크 액세스를 허용하세요.
3. OBS에서: 도구 → WebSocket 서버 설정 → 활성화. 비밀번호를 설정했다면 TapDeck 설정에 입력하세요.
4. Discord: 키 바인딩을 한 번만 추가하세요(설정 → 키 바인딩): 음소거 = Ctrl+Shift+M, 헤드셋 음소거 = Ctrl+Shift+D, 화면 공유 = Ctrl+Shift+S.
5. TeamSpeak: ClientQuery 플러그인을 활성화하고 API 키를 TapDeck 설정에 붙여넣으세요.
6. Streamlabs: API 토큰(설정 → 원격 제어)을 TapDeck 설정에 붙여넣으세요.

## 빌드

```bash
dotnet publish TapDeck/TapDeck.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
# linux-x64 / osx-arm64 / osx-x64 work the same way
```

## 크레딧 및 라이선스

TapDeck는 Gabriel Freitas의 [DroidDeck](https://github.com/ggfto/DroidDeck)에서 영감을 받아 독립적으로 재구상한 작품입니다. Apache License 2.0으로 배포됩니다. LICENSE를 참조하세요. DroidDeck나 Elgato와는 관련이 없습니다.
