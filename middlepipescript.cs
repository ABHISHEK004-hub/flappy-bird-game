using UnityEngine;

public class middlepipescript : MonoBehaviour
{
    public Logicscript Logic;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       Logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<Logicscript>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.layer == 3)
        {
            Logic.addScore(1);
        }
        
    }
}
