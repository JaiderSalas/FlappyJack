using UnityEngine;
using System.Collections;
public class JackScript : MonoBehaviour
{

    public Rigidbody2D myRigidbody;
    public float JumpStrengt;
    public LogicScript logic;
    public bool jackIsAlive = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();

    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space) == true && jackIsAlive == true)
        {myRigidbody.linearVelocity = Vector2.up * JumpStrengt;}
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        logic.gameOver();
        jackIsAlive = false; 
    }
}
