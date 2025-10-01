using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class birdScript : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public float flapStrenght;
    public Logicscript Logic;
    public bool birdIsAlive = true;

    void Start()
    {
        Logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<Logicscript>();
    }

    void Update()
    {
        if (birdIsAlive && (WasScreenTapped() || Input.GetKeyDown(KeyCode.Space)))
        {
            myRigidbody.linearVelocity = Vector2.up * flapStrenght;
        }
    }

    bool WasScreenTapped()
    {
        // Check if there's at least one touch and it just began (a tap)
        return Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Logic.gameOver();
        birdIsAlive = false;
    }
}
