using UnityEngine;

public class GameMain : MonoBehaviour
{
    [SerializeField]
    GameObject panele;
    [SerializeField]
    GameObject mainGame;

    bool gameon=false;
    int sucoa=0;
    float taima = 0f;
    private void Start()
    {
        sutatredy();  
    }

    private void Update()
    {
        
        if (gameon) 
        {
            gameMain();
        }
    }
    public void sutatredy()//ゲーム開始前 
    {
        panele.SetActive(true);
        mainGame.SetActive(false);
    }
    public void startgame()//ゲームスタート
    {
        panele.SetActive(false);
        mainGame.SetActive(true);
        //gameMain();
    }
    private void gameMain() //ここにゲームの処理を書きたい
    {

    
    }





}


