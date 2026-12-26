[English](../README.md) · [Magyar](README.hu.md) · [Deutsch](README.de.md) · [Español](README.es.md) · [Français](README.fr.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [Polski](README.pl.md) · [Русский](README.ru.md) · [中文](README.zh.md) · [日本語](README.ja.md) · [한국어](README.ko.md)

# TapDeck

**スマホがコントローラーになります。** TapDeck はスマホを PC 用のストリームデッキに変えます。専用のデスクトップウィンドウに、OBS、Discord、TeamSpeak、Streamlabs、vMix、メディア用の大きなボタンが並びます。ブラウザの設定画面も IP アドレスの入力も不要です。QR コードを読み取るだけでペアリング完了です。

![TapDeck demo](../assets/demo.gif)

## 機能

- **専用デスクトップウィンドウ**（Windows、Linux、macOS）— ブラウザのタブではありません
- スマホとの **QR ペアリング**（iPhone/Android、ホーム画面に追加すれば全画面アプリ感覚）
- **インストール済み配信アプリを自動検出**：OBS Studio、Streamlabs Desktop、vMix、XSplit、PRISM、Twitch Studio、TeamSpeak
- TapDeck と一緒に **OBS を自動起動**、obs-websocket 経由で OBS を完全制御（配信、録画、シーン、ミュート）
- **Streamlabs** の配信/録画/シーン制御（API トークン）、**vMix** の配信/録画、**TeamSpeak** のミュート/スピーカーミュート/離席（ClientQuery）
- **全アプリ分のプリセット**、または全 40 ボタンをプログラム別にグループ化した 1 つのデッキ
- **簡単な編集**：フォームでボタン追加、一括追加、一括選択・削除
- **システムモニター**：CPU、RAM、GPU（NVIDIA）、ネットワーク、ディスク、稼働時間 — デスクトップでもスマホでも
- **6 つのデザイン**：LuxAuto Gold、Obsidian Neon、Cyber Cyan、Glass Teal、Sunset、Minimal Light
- 自動検出付き **12 言語**：ハンガリー語、英語、ドイツ語、スペイン語、フランス語、ポルトガル語、イタリア語、ポーランド語、ロシア語、中国語、日本語、韓国語
- ボタンはウィンドウサイズに合わせて伸縮。右クリックで編集できます

## 使い方

1. PC で TapDeck を起動します。OBS がインストールされていれば自動で起動します。
2. スマホのカメラで QR コードを読み取ります（同じ Wi-Fi）。Windows ファイアウォールが確認を求めたら、プライベートネットワークへのアクセスを許可してください。
3. OBS で：ツール → WebSocket サーバー設定 → 有効化。パスワードを設定した場合は、TapDeck の設定に入力してください。
4. Discord：一度だけキーバインドを追加します（設定 → キーバインド）：ミュート = Ctrl+Shift+M、スピーカーミュート = Ctrl+Shift+D、画面共有 = Ctrl+Shift+S。
5. TeamSpeak：ClientQuery プラグインを有効化し、API キーを TapDeck の設定に貼り付けます。
6. Streamlabs：API トークン（設定 → リモートコントロール）を TapDeck の設定に貼り付けます。

## ビルド

```bash
dotnet publish TapDeck/TapDeck.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
# linux-x64 / osx-arm64 / osx-x64 work the same way
```

## クレジットとライセンス

TapDeck は、Gabriel Freitas 氏の [DroidDeck](https://github.com/ggfto/DroidDeck) にインスパイアされた独立した再構想です。Apache License 2.0 で公開されています。LICENSE をご覧ください。DroidDeck や Elgato とは無関係です。
