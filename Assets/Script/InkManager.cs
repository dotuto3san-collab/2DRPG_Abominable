using UnityEngine;
using Ink.Runtime;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class InkManager : MonoBehaviour
{
    // どこからでもこのInkManagerを呼べるようにする(シングルトン)
    public static InkManager Instance {get ; private set;}
    // choiceManagerがボタンを持っているかどうかで判定
    public bool IsChoosing => choiceManager.transform.childCount > 0;

    [Header("参照設定")]
    // 文字を表示したいNameTextを参照する
    [SerializeField] private TextMeshProUGUI nameText;
    // 文字を表示したいテキストボックスを入れる為の枠
    [SerializeField] private TextMeshProUGUI dialogueText;
    // 会話ウィンドウの表示、非表示をするためにどのCanvasを操るかを指定する枠
    [SerializeField] private GameObject dialoguePanel;
    // ボタンに関するクラスへの参照
    [SerializeField] private ChoiceManager choiceManager;
    // 会話ウィンドウを上から下に表示するアニメーションの参照
    [SerializeField] private Animator panelAnimator;
    // 次へ進む三角のアイコンを参照
    [SerializeField] private Animator nextIconAnimator;
    
    // Inkの物語の状態を保持する変数
    private Story story; 
    // 現在動いているタイピング演出を覚えるための変数
    private Coroutine typingCoroutine;
    // タイピング中かどうか
    private bool isTyping;
    // Animationが終了したかどうか
    private bool isAnimationFinished = false;
    // 分岐選択の選択直後の選択フラグ
    private bool isInputPostChoiceDelay;

    // Startより早く実行される
    void Awake()
    {
        // InstanceにInstanceを入れる
        Instance = this;   
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // もしボタンが押された場合に選んだものを渡す
        if(choiceManager != null)
        {
            choiceManager.OnChoiceSelected += OnClickChoice;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    // ストーリー(Ink)を開始する
    public void StartStory(TextAsset inkJson)
    {
        // 現在の選択(メニューボタンなど)を解除して決定キーを会話に集中させる
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
        // storyにinkJsontextファイルを入れる
        story = new Story(inkJson.text);
        // 会話が始まったので会話ウィンドウを表示
        dialoguePanel.SetActive(true);
        // 初期状態では三角アイコンは隠しておく
        if(nextIconAnimator != null)
        {
            nextIconAnimator.Play("NextIcon_Hidden");
        }
        Debug.Log($"捜査対象のAnimator:{panelAnimator.name},コントローラー:{panelAnimator.runtimeAnimatorController.name}");

        // 会話ウィンドウを開くアニメーションを開始
        if (panelAnimator != null)
        {
            if (panelAnimator.runtimeAnimatorController != null)
            {
                panelAnimator.SetBool("isOpen", true);
            }
            else
            {
                Debug.LogWarning($"{panelAnimator.name}にAnimator Controllerが設定されていません");
            }
        }
        // 文を生成する関数
        ContinueStory();
    }

    // 会話中にどの状態か判定し対応した処理を行う
    public void OnSubmit()
    {
        Debug.Log("OnSubmitを受信");
        // 物語が始まっていなければ何もしない
        if (story == null) return;

        // もし分岐選択をしている最中なら下記のプログラムを無視
        if (IsChoosing) return;

        // もしタイピング中にZキーが押されたら
        if (isTyping)
        {
            // そのセリフの全文を表示する関数を呼び出す
            FinishTypingEarly();
        }
        // 会話文に続きがある場合
        else if (story.canContinue)
        {
            Debug.Log("次のセリフに移ります");
            // 会話文を続ける関数を呼び出す
            ContinueStory();
        }
        else
        {
            // 物語を終了する関数を呼び出す
            FinishStory();
        }
    }

    // 会話ウィンドウを開くAnimationによって実行される関数
    public void OnPanelOpenComplete()
    {
        // 会話ウィンドウが開き終わったフラグを立てる
        isAnimationFinished = true;
    }

    // 現在の行の全文字列を保持
    private string text = ""; 

    // 会話文を表示する
    void ContinueStory()
    {
        // もしタイピング中なら
        if (typingCoroutine != null)
        {
            // コルーチンを止める
            StopCoroutine(typingCoroutine);
        }
        // もしchoiceManagerが参照されているなら
        if (choiceManager != null)
        {
            // ボタンをまっさらにする
            choiceManager.ClearChoices();
        }
        // Inkから次の1行を取得してtextに格納
        text = story.Continue();
        // 名前表示に関する処理を行う
        HandleTags();
        // =====Debug textに格納した文字をデバッグに表示=====
        Debug.Log(text);
        // dialogueTextにtextに格納した文字をまた入れる
        dialogueText.text = text;
        // コルーチンを開始する
        typingCoroutine = StartCoroutine(TypeText(text));
    }

    private void HandleTags()
    {
        // 現在の行についているタグ(# name:)などを全て取得
        List<string> currentTags = story.currentTags;

        // 名前を一旦リセット(タグがない行で前の名前が残らないようにする)
        if(nameText != null)
        {
            nameText.text = "";
        }

        // 名前タグの文字を取り出していく
        foreach (string tag in currentTags)
        {
            // "name:"名前という形式のタグを探す
            if (tag.StartsWith("name:"))
            {
                // NameTagを"name:"と"(名前)"に分けて、"name:"を消して、Trim()で余白を削除しnameに代入
                string name = tag.Replace("name:","").Trim();
                if(nameText != null)
                {
                    // 先ほどトリミングした名前を表示(InkのnameTagのname:部分は表示されない)
                    nameText.text = name;
                }
            }
        }
    }

    // 一文字ずつタイピングする(コルーチン)
    IEnumerator TypeText(string line)
    {
        // 新しいセリフが始まった場合、三角のマークを非表示
        if (nextIconAnimator != null) nextIconAnimator.Play("NextIcon_Hidden");
        // まず文字を空にする(new textとかが初期で入った時の対策)
        dialogueText.text = "";
        // タイピング中フラグを立てる
        isTyping = true;
        // すでにisOpenがtrueなら無視
        if (panelAnimator.GetBool("isOpen") && !isAnimationFinished)
        {
            // Animationによって会話ウィンドウが開くまで待機
            while (!isAnimationFinished)
            {
                yield return null;
            }
        }

        // 文字列を一文字ずつに分けて、一文字、二文字と処理を行う
        foreach(char letter in line.ToCharArray())
        {
            // 文字をdialogueTextに継ぎ足ししていく
            dialogueText.text += letter;
            // ()内の時間分待った後に次の文字に進む
            yield return new WaitForSeconds(0.05f);
        }

        // タイピング中フラグを下ろす
        isTyping=false;
        // タイピング中でないことを示す
        typingCoroutine = null;

        // 文字表示が終了したのでここで点滅アニメーションを開始する
        if(nextIconAnimator != null)
        {
            // 選択肢がないときだけ出すように制限
            if(story.currentChoices.Count == 0)
            {
                // 次へ進む三角アイコンの表示と点滅Animationを再生
                nextIconAnimator.Play("NextIcon_Blink");
            }
        }

        // 文字を全部表示した後に分岐があるか確認、表示する関数呼び出し
        DisplayChoices();
    }

    // 画面に選択肢を表示する
    void DisplayChoices()
    {
        // 選択肢が出てくるなら三角アイコンを非表示
        if (nextIconAnimator != null) nextIconAnimator.Play("NextIcon_Hidden");
        // もしInkデータに選択肢データがある場合、ChoiceManagerにボタンの生成を要求
        if(story.currentChoices.Count > 0 && choiceManager != null)
        {
            choiceManager.CreateChoices(story.currentChoices);
        }
    }

    // クリック時の処理
    void OnClickChoice(int choiceIndex)
    {
        // Inkに選択結果を伝える
        story.ChooseChoiceIndex(choiceIndex); 
        // ボタンを消す
        if (choiceManager != null) choiceManager.ClearChoices();

        // 入力無視フラグを立てる関数を呼び出す
        StartCoroutine(ChoiceInputDelayRoutine());

        // 次の文を表示
        ContinueStory();
    }

    IEnumerator ChoiceInputDelayRoutine()
    {
        // ここでフラグを立てる
        isInputPostChoiceDelay = true;

        // 0.2秒ほど入力を無視する
        yield return new WaitForSeconds(0.2f);
        isInputPostChoiceDelay = false;
    }

    // 会話中にもう一度ZキーorEnterを押すと文字を最後まで一気に表示する
    void FinishTypingEarly()
    {
        if (isInputPostChoiceDelay) return;

        // もしタイピング中なら
        if(typingCoroutine != null)
        {
            // コルーチンを止める
            StopCoroutine(typingCoroutine);
        }
        // dialogueTextにtextの文をそのまま入れる
        dialogueText.text = text;
        // タイピング中フラグを下ろす
        isTyping = false;
        // タイピング中でないことを示す
        typingCoroutine = null;
        // 飛ばした瞬間に三角アイコンを表示
        if(nextIconAnimator != null && story.currentChoices.Count == 0)
        {
            Debug.Log("Show trigger fired");
            // 三角アイコンを表示
            nextIconAnimator.Play("NextIcon_Blink");
        }
        DisplayChoices();
    }

    //　会話を終了する
    void FinishStory()
    {
        // =====Debug 物語を終了したことを告知=====
        Debug.Log("物語は終了しました");
        // 物語終了時にAnimationを閉じる
        if(panelAnimator != null)
        {
            panelAnimator.SetBool("isOpen", false);
        }
        // 物語終了時に一番最初のAnimation終了フラグを閉じる
        isAnimationFinished = false;
        // 会話ウィンドウを非表示にする
        dialoguePanel.SetActive(false);
        // storyに入っていたjsonファイルを空にする
        story = null;
        // 会話終了時に再度会話を始めないように0.1秒間をあけて操作ロックを解除
        Invoke("UnlockPlayer", 0.1f);
    }

    // プレイヤーの入力ロックを解除する
    void UnlockPlayer()
    {    
        // ここでプレイヤーの入力ロックを解除する
        MainMove player = UnityEngine.Object.FindFirstObjectByType<MainMove>();
        if (player != null)
        {
            // GameManagerで会話モードを解除する
            GameManager.Instance.ChangeState(GameState.Exploring);
        }
    }
}
