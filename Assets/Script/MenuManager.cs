using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    public static MenuManager Instance {  get; private set; }

    [Header ("UI設定")]
    // 開くメニューをInspectorにて参照
    [SerializeField] private GameObject menuPanel;
    // メニューを開いた際に最初に選択されるボタンをInspectorにて参照
    [SerializeField] private GameObject firstSelectedButton;

    [Header ("メニューボタン画像設定")]
    // メニューを開くためのボタンをInspectorにて参照
    [SerializeField] private Image menuButtonImage;
    // Inspectorにて、通常時の画像スプライトを参照
    [SerializeField] private Sprite normalSprite;
    // Inspectorにて、使えない時の画像スプライトを参照
    [SerializeField] private Sprite disabledSprite;

    // メニューを開いているかどうかをチェック  
    private bool isMenuOpen = false;

    private void Awake()
    {
        // インスタンスの宣言
        Instance = this;
        // メニュー画面を無効化(gameが始まった時はまだ表示しない)
        if(menuPanel != null ) menuPanel.SetActive( false );
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // ボタンの見た目を変更
        UpdateMenuButtonVisual();

        // もしCTRLが押されたら
        if (Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.RightControl))
        {
            

            // かつ、もしメニューが開ける状態なら
            if (CanOpenMenu())
            {
                // メニュー画面を切り替える関数を実行
                ToggleMenu();
            }
        }
        // もしメニュー画面を開いているなら
        if(isMenuOpen)
        {
            // マウスによる誤操作を検知
            HandleMenuLogic();
        }
    }
    // ボタンの見た目を変更
    private void UpdateMenuButtonVisual()
    {
        // もしメニューボタンが参照されてない場合は下記の処理を無視
        if (menuButtonImage == null) return;

        // 遷移中かあるいは会話中か確認
        bool shouldShowDisabled = 
            GameManager.Instance.IsSceneTransitioning||
            GameManager.Instance.CurrentState == GameState.Dialogue;

        // もしメニューを開けないタイミングなら
        if (shouldShowDisabled)
        {
            // メニューが使えない時の画像に切り替える
            menuButtonImage.sprite = disabledSprite;
        }
        // メニューを開けるなら
        else
        {
            // メニューが使えるときの画像に切り替える
            menuButtonImage.sprite = normalSprite;
        }
    }

    // メニュー画面を開けるかどうかを検査
    private bool CanOpenMenu()
    {
        // すでに会話中(Dialogue)なら開かせない
        if (GameManager.Instance.CurrentState == GameState.Dialogue) return false;
        // 既にイベント中で、かつメニューが開いてないなら開かせない
        if(GameManager.Instance.CurrentState == GameState.Event && !menuPanel.activeSelf ) return false;
        // シーン切り替え中ならメニューを開かせない
        if(GameManager.Instance.IsSceneTransitioning) return false;
        // Trueを返し、メニューが開けると明示する
        return true;
    }

    // メニュー画面を開くための関数
    public void ToggleMenu()
    {
        // メニュー画面の状態を反転
        isMenuOpen = !isMenuOpen;
        // 画面が開いているなら閉じる、画面が閉じているなら開く(フラグ状態によって変更)
        menuPanel.SetActive( isMenuOpen );

        // もしメニュー画面が開いているなら
        if( isMenuOpen )
        {
            // メニューが開いたので状態変更(移動ロック)
            GameManager.Instance.ChangeState(GameState.Menu);
            // メニューを開いた瞬間にボタンを選択状態にする
            if(firstSelectedButton != null )
            {
                EventSystem.current.SetSelectedGameObject(firstSelectedButton);
            }
        }
        else
        {
            // メニューを閉じたので探索状態に戻す
            GameManager.Instance.ChangeState(GameState.Exploring);
        }
    }

    // マウスによる誤操作を対策
    private void HandleMenuLogic()
    {
        // マウスの左クリックを検知
        if (Input.GetMouseButtonDown(0))
        {
            // もしクリックした場所がUIの上でない(画面外をクリックした)なら閉じる
            if (!EventSystem.current.IsPointerOverGameObject())
            {
                ToggleMenu();
                // メニューを閉じたので処理を終了
                return;
            }
        }

        // もしマウス操作などで選択状態が外れたら、強制的に戻す
        if(EventSystem.current.currentSelectedGameObject == null)
        {
            EventSystem.current.SetSelectedGameObject(firstSelectedButton);
        }
    }
}
