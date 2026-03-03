using UnityEngine;

public class AnimationEventForwarder : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnPanelOpenComplete()
    {
        // シングルトン経由でInkManagerの関数を叩く
        if(InkManager.Instance != null)
        {
            InkManager.Instance.OnPanelOpenComplete();
        }
    }
}
