using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D PlaneRb;
    public float Wind;
    public Sprite goingup, goingdown;
    public Logic logic;
    public bool playerAlive = true;

    private SpriteRenderer spriteRenderer;

    void Start()
    {
        // Keep Inspector assignments, but provide safe fallbacks when references are missing.
        if (PlaneRb == null)
        {
            PlaneRb = GetComponent<Rigidbody2D>();
        }

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (logic == null)
        {
            GameObject logicObject = GameObject.FindGameObjectWithTag("Logic");
            if (logicObject != null)
            {
                logic = logicObject.GetComponent<Logic>();
            }
        }

        if (PlaneRb == null || logic == null)
        {
            Debug.LogError("PlayerMovement requires a Rigidbody2D and a Logic component.", this);
        }
    }

    void Update()
    {
        if (PlaneRb == null || logic == null || !playerAlive || Logic.isPaused)
        {
            return;
        }

        if (Input.GetButtonDown("Jump"))
        {
            PlaneRb.velocity = Vector2.up * Wind;
        }

        if (spriteRenderer != null)
        {
            Sprite targetSprite = PlaneRb.velocity.y > -1 ? goingup : goingdown;
            if (targetSprite != null)
            {
                spriteRenderer.sprite = targetSprite;
            }
        }

        if (PlaneRb.position.y > 5 || PlaneRb.position.y < -5)
        {
            playerAlive = false;
            logic.GameOver("ahsoka");
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!playerAlive || logic == null || Logic.isPaused)
        {
            return;
        }

        if (collision.gameObject.CompareTag("MiniPlane"))
        {
            playerAlive = false;
            logic.GameOver("miniplane");
            Debug.Log("mini plane death");
        }
        else if (collision.gameObject.CompareTag("Enemy"))
        {
            playerAlive = false;
            logic.GameOver("tree");
            Debug.Log("tree death");
        }
    }
}
