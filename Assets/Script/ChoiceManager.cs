using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using Ink.Runtime;
using System;
using System.Collections.Generic;

public class ChoiceManager : MonoBehaviour
{
    [Header("UI設定")]
    // ボタンの元となるObjectを参照
    [SerializeField] private GameObject choiceButtonPrefab; 
    // ボタンを並べる親要素Objectを参照
    [SerializeField] private Transform choiceContainer; 

    // ボタンが押されたことを外部クラスに伝える
    public event Action<int> OnChoiceSelected;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // ボタンを表示する命令
    public void CreateChoices(List<Choice> choices)
    {
        ClearChoices(); // 前のボタンが残っていたら掃除する
        GameObject firstButton = null; // 最初のボタンを覚える変数

        // ボタンを生成する
        foreach (Choice choice in choices)
        {
            // ボタンを生成してContainerの子にする
            GameObject buttonObj = Instantiate(choiceButtonPrefab, choiceContainer);
            // 最初の一個を記憶
            if (firstButton == null) firstButton = buttonObj;

            // buttonのテキストを取得
            TextMeshProUGUI buttonText = buttonObj.GetComponentInChildren<TextMeshProUGUI>();
            // ボタンに書いてあるNewTextをInkの選択肢文に書き換える
            if (buttonText != null) buttonText.text = choice.text;

            // UnityのButtonコンポーネントに、クリックされた時の動きを登録する
            int index = choice.index;
            // 自動的にリストを作成、各選択肢に番号を割り振る
            buttonObj.GetComponent<Button>().onClick.AddListener(() =>
            {
                Debug.Log("ボタンが押されました");
                // ボタンが押されたことを通知
                OnChoiceSelected?.Invoke(index);
            });
        }
        // とりあえず一番目のボタンを仮選択状態(Zキーを押せば選択される状態)にする
        if(firstButton != null)
        {
            EventSystem.current.SetSelectedGameObject(firstButton);

            Button btn = firstButton.GetComponent<Button>();
            if(btn != null)
            {
                btn.Select();
                btn.OnSelect(null);
            }
        }
    }

    // 分岐選択が終わったら、ボタンを削除する
    public void ClearChoices()
    {
        // 生成した個数分ボタンを削除する
        foreach(Transform child in choiceContainer)
        {
            Destroy(child.gameObject);
        }
    }
}
