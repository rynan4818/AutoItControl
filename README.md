# AutoItControl
BeatSaberで[AutoIt](https://www.autoitscript.com/site/autoit/)を使って外部ソフトをコントロールするmodです。

# インストール方法
1. [リリース](https://github.com/rynan4818/AutoItControl/releases)から最新のzipファイルをダウンロードして下さい。
2. BeatSaberのゲームフォルダに以下をコピーして下さい。
    - Pluginフォルダに`AutoItControl.dll`をコピーして下さい。
    - Libsフォルダに`AutoItX3.Assembly.dll` と `AutoItX3_x64.dll` をコピーして下さい。

# 機能と設定について
ゲーム内のMOD設定画面（BSML）から「AutoIt Control」の各種機能の有効/無効などの設定を行うことができます。
本MODには、大まかに以下の2つの自動制御機能があります。

1. **Time Based AutoIt (曲時間連動)**
    - 曲ごとに用意したスクリプトファイル(`SongAutoIt.json`)の指定曲時間にキーを送信します。
2. **Event Based AutoIt (イベント連動)**
    - コンボ数、ミス、クリアなどゲーム内の特定のイベントが発生した際にキーを送信します。

## MOD設定画面（UI）の設定項目について
ゲーム内のMOD設定画面からは、以下の項目の設定が可能です。
<img width="714" height="439" alt="image" src="https://github.com/user-attachments/assets/5f131cd2-c6d1-419d-823f-534265c106e6" />

<img width="737" height="402" alt="image" src="https://github.com/user-attachments/assets/e6850775-8c64-4473-bf3e-90219de123c5" />

### 基本設定
- **Enable Time Based AutoIt**: 曲時間連動スクリプト機能の有効/無効
- **Use Song Specific Script**: 曲ごとの専用スクリプトファイル(`SongAutoIt.json`)を使用するかの有効/無効
- **Enable Event Based AutoIt**: 各種ゲームイベント連動機能の有効/無効
- **Send Key Down Delay (ms)**: キーストローク中のキーを押してから離すまでの時間
- **Win Wait Delay (ms)**: ウィンドウがアクティブになるのを待機する時間
- **Enable Win Activate**: プレイ開始時に指定ウィンドウをアクティブ（最前面）にする機能の有効/無効。隣に現在設定されている対象ウィンドウタイトル(`winActivateTitle`)が表示されます

### イベント判定設定 (Event Based AutoIt)
以下の各項目について、それぞれのイベント発生時にキー送信を行うかどうかを個別にON/OFF可能です。
右側に現在割り当てられているキー送信の内容が表示されます。

- **Game Start Event**: 譜面プレイ開始時
- **Game End Event**: 譜面プレイ終了時（メニューに戻る時など）
- **Pause Event**: ポーズ（一時停止）時
- **Resume Event**: ポーズ解除（レジューム）時
- **Combo Event**: コンボ数が指定数に達する毎にトリガーします。UIから「**Combo Trigger Count**」でトリガーするコンボ数間隔を設定できます。
- **Combo Drop Event**: コンボが途切れた時
- **Miss Event**: ノーツを見逃したり斬り間違えたりした時
- **Bomb Event**: 爆弾を斬ってしまった時
- **Clear Event**: 譜面をクリアした時
- **Fail Event**: 譜面を失敗（フェイル）した時
- **Full Combo Event**: フルコンボでクリアした時

---

## 各種キー割り当ての手動設定 (UserData/AutoItControl.json)

前述の各イベントで実際に送信されるキーやアクティブにするウィンドウなどは、ゲーム内のUIからは直接変更できないため、設定ファイルを手動で編集する必要があります。

BeatSaberのインストールフォルダ内にある `UserData/AutoItControl.json` を、メモ帳などのテキストエディタで開いて編集してください。

ファイル内には、各イベントごとに `〜EventAction` という名前のブロックが用意されています（例: `gameStartEventAction`, `comboEventAction` など）。

```json
  "gameStartEventAction": {
    "SendKeys": "0",
    "SendFlag": 0,
    "ControlSendTitle": "",
    "ControlSendText": "",
    "ControlSendControlID": "",
    "ControlSendStringText": "",
    "ControlSendFlag": 0
  },
```

### 変更方法
上記JSONの値を書き換えることで設定を行います。

1. **通常のキー送信を利用する場合:**
   - `SendKeys` に送信したいキーを指定します。（例："1" や "{ESC}"、"^!a"など）。AutoItの[Send](https://www.autoitscript.com/autoit3/docs/functions/Send.htm)関数を使用します。[Send関数の日本語訳(但し古いので注意)](https://open-shelf.appspot.com/AutoIt3.3.6.1j/html/functions/Send.htm)
2. **バックグラウンド送信 (ControlSend) を利用する場合:** AutoItの[ControlSend](https://www.autoitscript.com/autoit3/docs/functions/ControlSend.htm)関数を使用します。[ControlSend関数の日本語訳(但し古いので注意)](https://open-shelf.appspot.com/AutoIt3.3.6.1j/html/functions/ControlSend.htm)
   - `ControlSendTitle` に対象ウィンドウのタイトルを指定します。
   - `ControlSendControlID` に対象アプリのControlIDを指定します。
   - `ControlSendStringText` に送信するキーを指定します。
3. **ウィンドウを自動で前面に出す機能(Win Activate)の対象タイトルを変更する場合:**
   - ファイル上部にある `"winActivateTitle": ""` の項目に対象ウィンドウタイトルを書き換えます。

変更して保存した後、BeatSaberを起動してMOD設定画面を開くと、UI上で `[Send: 0]` のように表示内容に反映されていることが確認できます。

# 曲時間連動スクリプトの使用方法 (Time Based AutoIt)
MOD設定画面から「Enable Time Based AutoIt」を有効にします。さらに「Use Song Specific Script」を有効にした状態で、譜面フォルダに`SongAutoIt.json`と言う名前でスクリプトのJSONファイルを作成します。

## Sendコマンド

Sendコマンドは、AutoItの[Send](https://www.autoitscript.com/autoit3/docs/functions/Send.htm)関数を使用します。

※[Send関数の日本語訳(但し古いので注意)](https://open-shelf.appspot.com/AutoIt3.3.6.1j/html/functions/Send.htm)

これは、現在アクティブ（前面に出ている）なウィンドウを対象にキーボード送信します。要するに、手でキーボードを打つのと全く一緒です。

これは、注意しないと想定外のソフトにキーボード送信する可能性があり、誤作動の危険があります。

とりあえず、[バーチャルモーションキャプチャー](https://vmc.info/)の表情制御をしてみます。

例として、こんな感じでショートカットキーで表情を設定した場合。

![image](https://user-images.githubusercontent.com/14249877/173230744-45c5503b-56ec-41c6-9c96-758be11a92d6.png)

下記スクリプトを作成すると
- 譜面スタート時に`VirtualMotionCapture`というタイトルで始まるウィンドウをアクティブ（前面)にする
- 曲時間5.5秒の時にキーボードで`1`を送信して表情をFunに設定
- 曲時間6.5秒の時にキーボードで`2`を送信して表情をSorrowに設定
- 曲時間7.5秒の時にキーボードで`3`を送信して表情をBlinkに設定
- 曲時間8.5秒の時にキーボードで`4`を送信して表情をJoyに設定

となります。

バーチャルモーションキャプチャーはウィンドウが非アクティブでも反応しますので、特にアクティブにしなくても大丈夫ですが、想定外のソフトがアクティブになっていた場合にキー送信されるので、誤作動防止の為アクティブ化の処理を入れています。

    {
      "WinActivate": "VirtualMotionCapture",
      "TimeScript": [
        {
          "SongTime": "5.5",
          "Send": {
            "keys": "1"
          }
        },
        {
          "SongTime": "6.5",
          "Send": {
            "keys": "2"
          }
        },
        {
          "SongTime": "7.5",
          "Send": {
            "keys": "3"
          }
        },
        {
          "SongTime": "8.5",
          "Send": {
            "keys": "4"
          }
        }
      ]
    }

上の例では適当に1,2,3,4とかにしましたが、あまり影響の無いショートカットキーに設定することをおすすめします。

JSONフォーマットのチェックには、[JSONきれい](https://tools.m-bsys.com/development_tooles/json-beautifier.php)とか整形＆チェックしてくれるサイトも多いので、事前チェックされることをオススメします。

### flagパラメータを使用する場合のTimeScriptのSendコマンド
    {
      "SongTime": "8.5",
      "Send": {
        "keys": "+",
        "flag": "1"
    }

### SendコマンドのJSONの説明

- **WinActivate** : 譜面のスタート時にこの名前で始まるタイトルのウィンドウをアクティブ（前面）にします。
    - この機能を使用しない場合は、項目自体を削除して下さい。
- **TimeScript** : 曲時間ごとに送信するキーのリストを配列にします。
- **SongTime** : キー送信したい曲時間(秒)です。
    - 現状は00:50 のような表記に対応していませんので1:10.5の場合は70.5と指定して下さい。
- **Send** : AutoItの[Send](https://www.autoitscript.com/autoit3/docs/functions/Send.htm) 関数を使用します。
    - パラメータをJSONオブジェクトで指定します。
- **keys** : Send関数のkeysパラメータです。
    - 入力した内容がキーとして送信されます。CTRLやSHIFTなどを押しながらは特殊文字で指定します。
    - 例:CTRL+ALT+a → "^!a"
- **flag** : Send関数のflagパラメータです。
    - "1"を指定すると、`!` `+` `^` `#` `{` `}`などのAutoIt用の特殊文字をそのまま送信したい場合に指定します。
    - 項目がない場合はデフォルト値"0"になります。flagはあまり使わないと思います。

## ControlSendコマンド

ControlSendは、AutoItの[ControlSend](https://www.autoitscript.com/autoit3/docs/functions/ControlSend.htm)関数を使用します。

※[ControlSend関数の日本語訳(但し古いので注意)](https://open-shelf.appspot.com/AutoIt3.3.6.1j/html/functions/ControlSend.htm)

これは、ウィンドウのアクティブ状態は関係なく、指定したウィンドウの指定したコントロール（テキストボックスとか）に狙い撃ちでキーボード送信します。そのため、他のソフトが誤作動する危険性が無く、信頼性の高い制御方法になります。だだし、そのためにはcontrolIDと呼ぶ固有のIDを調べる必要があります。

なお、ControlSendはUnityで作られれたバーチャルモーションキャプチャーなどは制御できませんので、その場合はSendコマンドを使用して下さい。

OBS Studioを例に説明します。

[リリース](https://github.com/rynan4818/AutoItControl/releases)のAssetsにmodと一緒に`AutoItControlTEST.zip`が登録されています。その中の`Au3Info_x64.exe`を使って、controlIDの調査と事前テストが可能です。

起動すると下の画像の様なツールが開きますので、Finder Toolの丸い的マークをマウスドラッグでcontrolIDを調べたい対象のソフト(この場合はOBS)の適当な場所に持っていくと、色々情報が取得できます。この時にAutoIt InfoツールのControlタブのAdvanced Modeの項目が表示されれば、そのソフトはControlSendを使えます。

![image](https://user-images.githubusercontent.com/14249877/173356081-01539e16-d165-4b23-bc43-9f21725bbc18.png)

Advanced Modeをダブルクリックすると内容がコピーできますので、コピーします。

コピーできたら、JSONのTimeScriptを以下の様に設定します。

    {
      "SongTime": "5.5",
      "ControlSend": {
        "title": "OBS",
        "controlID": "[CLASS:Qt5152QWindowIcon]",
        "string": "1"
      }
    }

### ControlSendコマンドのJSONの説明

- **ControlSend** : AutoItの[ControlSend](https://www.autoitscript.com/autoit3/docs/functions/ControlSend.htm)関数を使用します。
    - パラメータをJSONオブジェクトで指定します。
- **title** : ControlSend関数のtitleパラメータです。
    - titleはウィンドウのタイトルで、AutoIt Infoツールで表示されたTitle欄がそうです。前方一致なのでバージョンまで含めると将来的に動かなくなりそうなので"OBS"だけにします。
- **controlID** : ControlSend関数のcontrolIDパラメータです。
    - controlIDは、先程調べたAdvanced Modeの内容ですが、コピーした内容は`[CLASS:Qt5152QWindowIcon; INSTANCE:2]`の様になっていたと思います。今回はOBSのショートカットキー設定を使う予定なので、制御対象がウィンドウであれば良いため`; INSTANCE:2`の部分は削除しています。
- **string** : ControlSend関数のstringパラメータです。
    - stringは、送信するキーボードの内容です。SendコマンドのKeysと同じです。
- **text** : ControlSend関数のtextパラメータです。
    - 例:`"text": "obs64"` 上記例では指定していませんが、textパラメータも指定可能です。対象ウィンドウをTitleだけでは絞り込めない場合に指定して下さい。
- **flag** : ControlSend関数のflagパラメータです。
    - 例:`"flag": "1"` 上記例では指定していませんが、Send関数のflagと同じ意味です。

※SendコマンドとControlSendコマンドはTimeScript上で混在して使用可能です。

ControlSendコマンドは、対象のウィンドウのTitleやcontrolIDを指定するため、正しく動作するか事前確認を行いたいと思います。そのため、`AutoItControlTEST.zip`に同封してあった`AutoItControlTEST.exe`が役立ちます。

AutoItControlTESTを使うとAutoItControlの動作を模擬してくれます。使いたいコマンドにチェックを入れて内容を入力してRUNを押すと、キーボード送信動作をしてくれます。スクリプト作成前に事前確認を行うのに便利だと思います。

![image](https://user-images.githubusercontent.com/14249877/173356107-d1df09f7-41ec-4236-8f3b-a052b8c2b507.png)
