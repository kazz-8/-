# TodoDesktopApp (WPF / MVVM)

Windows向けのToDoデスクトップアプリです。MVVM構成で、JSON永続化に対応しています。

## 機能
- タスク追加（Enterキー対応）
- タスク完了切替
- タスク削除
- 自動保存（`%LocalAppData%/TodoDesktopApp/tasks.json`）

## 構成
- `Models`: ドメインモデル
- `ViewModels`: 画面状態とコマンド
- `Services`: 永続化
- `Commands`: 汎用コマンド
