using UnityEngine;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InteractDetector : MonoBehaviour
{
    // 調べることが出来るもの(NPCや宝箱など)をまとめるためのリスト
    private List<GameObject> currentTargets = new List<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        // MainMoveがついているObjectを探索、playerと命名
        MainMove player = UnityEngine.Object.FindFirstObjectByType<MainMove>();

        // ZキーorEnterが押されたら、リストの先頭にあるものを調べる
        if (Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.Return))
        {
            // プレイヤーの操作がロックされている場合
            if (player.isInputLocked)
            {
                // 現在選択中のボタンを取得
                GameObject selected = EventSystem.current.currentSelectedGameObject;
                if (selected != null)
                {
                    // 選んでいるものがボタンか確認
                    if(selected != null && selected.GetComponent<Button>() != null)
                    {
                        // ボタンが出ている状態でZキーを押して選択した場合はプログラムで実行
                        if (Input.GetKeyDown(KeyCode.Z))
                        {
                            selected.GetComponent<Button>().onClick.Invoke();
                        }
                        // Enterの場合はUnity側で処理
                        return;
                    }
                }
                Debug.Log("会話信号をInkManagerに送信");
                // 会話中ならInkManagerに信号を送る
                InkManager.Instance.OnSubmit();
            }
            // アクションボックス内に1個以上調べられるものがあるか確認
            else if(currentTargets.Count > 0)
            {
                Debug.Log("調査開始:{currentTargets[0]}");
                // リストの先頭をInteract
                Interact(currentTargets[0]);
            }
        }
    }

    // 実行機能(実行されたオブジェクトはobjとして扱う)
    void Interact(GameObject obj)
    {
        // Object内のDialogueTriggerを取り出す
        DialogueTrigger npc = obj.GetComponent<DialogueTrigger>();
        // もしNPCがいるなら
        if(npc != null)
        {
            // 親ObjectのPlayerの位置座標を渡して、NPC側で計算してもらう
            npc.LookAtPlayer(transform.root.position);
            // NPCからjsonファイルを取得
            TextAsset json = npc.GetStoryJson();
            // jsonファイルが見つかったら
            if(json != null)
            {
                Debug.Log(npc.GetNPCName() + "会話を開始します");
                //InkManagerに会話を始めさせる
                InkManager.Instance.StartStory(json);

                // ここでプレイヤーの入力ロックをする
                MainMove player = UnityEngine.Object.FindFirstObjectByType<MainMove>();
                if (player != null)
                {
                    // GameManagerで会話モードに変更
                    GameManager.Instance.ChangeState(GameState.Dialogue);
                }
            }
        }
        Debug.Log(obj.name + "を調べた!");
    }

    // アクションボックスにオブジェクトが入った時
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 何かに触れたら名前を表示
        Debug.Log("何かに触れた！相手は: " + collision.gameObject.name);

        // もし初めて話しかける場合
        if (!currentTargets.Contains(collision.gameObject))
        {
            // 対象をリストに追加
            currentTargets.Add(collision.gameObject);
        }
    }

    // アクションボックスがオブジェクトから離れた時
    private void OnTriggerExit2D(Collider2D collision)
    {
        // 対象をリストから削除
        currentTargets.Remove(collision.gameObject);
    }
}
