using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
public class player_contlol : MonoBehaviour
{

    [SerializeField]
    float spid=5f;
    [SerializeField]
    float xlimit = 12f;
    [SerializeField]
    float ylimit = 7f;
    

   
    public bool isPlayerOn=true;

   
   

    // Update is called once per frame
    void Update()
    {
        Vector3 pos;
        pos = Input.mousePosition;
        pos = Camera.main.ScreenToWorldPoint(new Vector3(pos.x,pos.y,10f));

        transform.position = Vector3.MoveTowards(transform.position, pos, spid * Time.deltaTime);
        //リミットが機能してない
        Vector3 pozi = transform.position;
        pozi.x = Mathf.Clamp(pozi.x, -xlimit, xlimit);
        pozi.y = Mathf.Clamp(pozi.y, -ylimit, ylimit);
        transform.position = pozi;
       
    }
}
