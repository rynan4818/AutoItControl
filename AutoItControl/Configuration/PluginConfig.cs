using System.IO;
using System.Runtime.CompilerServices;
using IPA.Config.Stores;

[assembly: InternalsVisibleTo(GeneratedStore.AssemblyVisibilityTarget)]
namespace AutoItControl.Configuration
{
    public class AutoItActionConfig
    {
        public virtual string SendKeys { get; set; } = "";
        public virtual int SendFlag { get; set; } = 0;

        public virtual string ControlSendTitle { get; set; } = "";
        public virtual string ControlSendText { get; set; } = "";
        public virtual string ControlSendControlID { get; set; } = "";
        public virtual string ControlSendStringText { get; set; } = "";
        public virtual int ControlSendFlag { get; set; } = 0;
    }

    internal class PluginConfig
    {
        public static PluginConfig Instance { get; set; }
        /// <summary>
        /// デフォルトのAutoItスクリプトファイルパスです。
        /// </summary>
        public static readonly string DefaultScriptPath = Path.Combine(IPA.Utilities.UnityGame.UserDataPath, "AutoItControl", "DefaultAutoIt.json");

        // BSIPAが値の変更を検出し、自動的に設定を保存したい場合は、'virtual'でなければなりません。

        /// <summary>
        /// AutoItスクリプトのファイルパス
        /// </summary>
        public virtual string autoItScriptPath { get; set; } = DefaultScriptPath;

        /// <summary>
        /// 時間指定ベースのAutoIt実行機能を有効にするかどうか
        /// </summary>
        public virtual bool enableTimeBasedAutoIt { get; set; } = true;

        /// <summary>
        /// イベントベースのAutoIt実行機能を有効にするかどうか
        /// </summary>
        public virtual bool enableEventBasedAutoIt { get; set; } = true;

        /// <summary>
        /// 曲専用AutoItスクリプトの有効・無効
        /// </summary>
        public virtual bool songSpecificScript { get; set; } = true;

        /// <summary>
        /// キーストローク中のキーを押してから離すまでの時間を変更します。単位は[ミリ秒]
        /// </summary>
        public virtual int sendKeyDownDelay { get; set; } = 50;

        /// <summary>
        /// ウィンドウ関連関数成功後の停止時間を変更します。単位は[ミリ秒]
        /// </summary>
        public virtual int winWaitDelay { get; set; } = 50;

        /// <summary>
        /// AutoItX実行時、キー送信先とするウィンドウタイトルを指定します。空の場合は無効です。
        /// </summary>
        public virtual string winActivateTitle { get; set; } = "";

        /// <summary>
        /// ウィンドウのアクティブ化を有効にするかどうか
        /// </summary>
        public virtual bool enableWinActivate { get; set; } = true;

        // ゲームイベント連動キー送信設定

        public virtual bool enableGameStartEvent { get; set; } = false;
        public virtual AutoItActionConfig gameStartEventAction { get; set; } = new AutoItActionConfig();

        public virtual bool enableGameEndEvent { get; set; } = false;
        public virtual AutoItActionConfig gameEndEventAction { get; set; } = new AutoItActionConfig();

        public virtual bool enablePauseEvent { get; set; } = false;
        public virtual AutoItActionConfig pauseEventAction { get; set; } = new AutoItActionConfig();

        public virtual bool enableResumeEvent { get; set; } = false;
        public virtual AutoItActionConfig resumeEventAction { get; set; } = new AutoItActionConfig();

        public virtual bool enableComboEvent { get; set; } = false;
        public virtual int comboTriggerCount { get; set; } = 50;
        public virtual AutoItActionConfig comboEventAction { get; set; } = new AutoItActionConfig();

        public virtual bool enableComboDropEvent { get; set; } = false;
        public virtual AutoItActionConfig comboDropEventAction { get; set; } = new AutoItActionConfig();

        public virtual bool enableMissEvent { get; set; } = false;
        public virtual AutoItActionConfig missEventAction { get; set; } = new AutoItActionConfig();

        public virtual bool enableBombEvent { get; set; } = false;
        public virtual AutoItActionConfig bombEventAction { get; set; } = new AutoItActionConfig();

        public virtual bool enableClearEvent { get; set; } = false;
        public virtual AutoItActionConfig clearEventAction { get; set; } = new AutoItActionConfig();

        public virtual bool enableFailEvent { get; set; } = false;
        public virtual AutoItActionConfig failEventAction { get; set; } = new AutoItActionConfig();

        public virtual bool enableFullComboEvent { get; set; } = false;
        public virtual AutoItActionConfig fullComboEventAction { get; set; } = new AutoItActionConfig();

        /// <summary>
        /// これは、BSIPAが設定ファイルを読み込むたびに（ファイルの変更が検出されたときを含めて）呼び出されます。
        /// </summary>
        public virtual void OnReload()
        {
            // 設定ファイルを読み込んだ後の処理を行う。
        }

        /// <summary>
        /// これを呼び出すと、BSIPAに設定ファイルの更新を強制します。 これは、ファイルが変更されたことをBSIPAが検出した場合にも呼び出されます。
        /// </summary>
        public virtual void Changed()
        {
            // 設定が変更されたときに何かをします。
        }

        /// <summary>
        /// これを呼び出して、BSIPAに値を<paramref name ="other"/>からこの構成にコピーさせます。
        /// </summary>
        public virtual void CopyFrom(PluginConfig other)
        {
            // このインスタンスのメンバーは他から移入されました
        }
    }
}
