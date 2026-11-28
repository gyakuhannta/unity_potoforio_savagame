using UnityEngine;

public class SceneManager : MonoBehaviour
{
    [SerializeField]
    GameObject title1;
    [SerializeField]
    GameObject title2;
    [SerializeField]
    GameObject StageSelect;



    private void Start()
    {
        title();
    }

    public void title()//タイトル画面
    {
        title1.SetActive(true);
        StageSelect.SetActive(false);

    }
    public void stageSelect()//ステージ選択 
    {
        title1.SetActive(false);
        StageSelect.SetActive(true);
    }

    public void maingame()//メインゲームシーンへ移動
    {

    }

}


