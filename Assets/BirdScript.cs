using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public float flapstrength;
    public LogicScript logic;
    public Animator anim;
    public bool birdIsAlive = true;
    private bool isDead = false;
       // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead)
        {
            transform.Rotate(0, 0, 360 * Time.deltaTime);
        }
        if (Keyboard.current.spaceKey.wasPressedThisFrame && birdIsAlive)
        {
            myRigidbody.linearVelocity = Vector2.up * flapstrength;
            anim.SetTrigger("Flap");   
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        isDead = true;
        transform.rotation = Quaternion.Euler(0, 0, 45);
        logic.gameOver();
        birdIsAlive = false;
    }
}
