
# MovieConverter

## 概要
MovieConverter は、動画ファイルから MJPEG ストリームを WebAPI 経由で配信する .NET 10 対応の Web アプリケーションです。

## 主な機能
- 指定した動画ファイルの MJPEG ストリーム配信
- H264/H265 コーデック対応
- IDRフレームのみ抽出オプション
- ffmpeg をバックエンドで利用
- DI（依存性注入）によるサービス設計

## 構成
- `Controllers/StreamController.cs` : WebAPI コントローラ（APIエンドポイント定義）
- `Controllers/StreamService.cs` : 動画フレーム抽出・変換サービス（IStreamService 実装）
- `Controllers/IStreamService.cs` : サービスインターフェース
- `Utils/` : ffmpeg チェックや NAL パーサ等のユーティリティ
- `Models/` : ffprobe などのデータモデル

## 依存
- .NET 10
- ffmpeg（パスが通っている必要あり）

## 使い方
1. ffmpeg をインストールし、パスを通してください。
2. プロジェクトをビルド・起動します。
3. WebAPI エンドポイント例:
   - `GET /api/stream/mjpeg?videoUrl=...&codec=H264&idrOnly=true`

### パラメータ
- `videoUrl` : 動画ファイルのURL（例: rtsp://... や http://...）
- `codec` : H264 または H265 を指定
- `idrOnly` : true でIDRフレームのみ抽出

### レスポンス
- Content-Type: `multipart/x-mixed-replace; boundary=frame`
- MJPEGストリーム（連続JPEG画像）

### 使用例（ブラウザで表示）
```html
<img src="http://localhost:5000/api/stream/mjpeg?videoUrl=https://example.com/sample_h265.mp4&codec=H265">
```

### 使用例（curlで保存）
```sh
curl "http://localhost:5000/api/stream/mjpeg?videoUrl=https://example.com/sample_h265.mp4&codec=H265" --output stream.mjpeg
```

## DI（依存性注入）について
- `StreamService` は `IStreamService` として DI コンテナに登録されています。
- コントローラではコンストラクタインジェクションでサービスを利用します。

## 注意事項
- 本アプリは検証・学習用途向けです。大容量動画や高負荷環境での利用時はご注意ください。
