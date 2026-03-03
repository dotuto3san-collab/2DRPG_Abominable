using UnityEngine;

// 現在のゲームの状態を表す配列
public enum GameState
{
    Exploring,  // 探検(自由行動)
    Dialogue,   // 会話中
    Event,      // イベント中
    Menu        // メニュー閲覧中
}

public class GameManager : MonoBehaviour
{
    // シングルトンとして確立(変更は子のクラス内のみ)
    public static GameManager Instance { get; private set; }
    // 今のゲーム状態を確立
    public GameState CurrentState { get; private set; }
    // シーンを切り替え中かどうか判定
    public bool IsSceneTransitioning { get; private set; }

    void Awake()
    {
        // 既に存在するなら自分を消す
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        // シングルトンを確立
        Instance = this;
        // シーンをまたいで保持
        DontDestroyOnLoad(gameObject);
        // 初期段階では自由に動ける状態にしておく
        ChangeState(GameState.Exploring );
    }

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    // 状態を切り替える関数
    public void ChangeState(GameState state)
    {
        // 現在のゲームの状態を更新
        CurrentState = state;
        Debug.Log("ゲーム状態が変更されました:" + state);

        // 状態に合わせてプレイヤーの動きを制御
        MainMove player = Object.FindFirstObjectByType<MainMove>();
        if (player != null)
        {
            // 会話中かイベント中ならロックを掛ける
            bool isLocked = (state == GameState.Dialogue || state == GameState.Event || state == GameState.Menu);
            player.isInputLocked = isLocked;

            // ロックされたアニメーションも強制停止
            if (isLocked)
            {
                Animator anim = player.GetComponent<Animator>();
                if(anim != null)
                {
                    anim.SetBool("IsMoving", false);
                }
            }
        }
    }
    // シーン切り替えフラグの変更関数
    public void SetSceneTransitioning(bool value)
    {
        // 他クラスで指定されたvalueがそのまま代入
        IsSceneTransitioning = value;
    }
}
