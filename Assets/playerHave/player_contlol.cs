using UnityEngine;
using UnityEngine.InputSystem;
public class player_contlol : MonoBehaviour
{

    [SerializeField]
    float spid=5f;
    [SerializeField]
    float xlimit = 8f;
    [SerializeField]
    float ylimit = 7.5f;

    Vector2 mousePos;
    Vector3 mouseWorldPos;
    public bool isPlayerOn=true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        mousePos = Mouse.current.position.ReadValue();
        mouseWorldPos = Camera.main.ScreenToWorldPoint(mousePos);
        if (Mouse.current==null)return;


        if (isPlayerOn==true)
        {
            Debug.Log(transform.position);
            transform.position = Vector2.MoveTowards(transform.position, mouseWorldPos, spid * Time.deltaTime);

            Vector2 pozi = transform.position;
            pozi.x = Mathf.Clamp(pozi.x, -xlimit, xlimit);
            pozi.y = Mathf.Clamp(pozi.y, -ylimit, ylimit);
            transform.position = pozi;

           
        }
        

        
    }
}
