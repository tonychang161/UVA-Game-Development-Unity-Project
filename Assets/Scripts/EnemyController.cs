using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float speed;
    Rigidbody2D rigidbody2d;

    public bool vertical;

    public float changeTime = 3.0f;
    float timer;
    int direction = 1;

    Transform player;

    Animator animator;

    // Start is called before the first frame update
    void Start()
    {
        rigidbody2d = GetComponent<Rigidbody2D>();
        timer = changeTime;
        animator = GetComponent<Animator>();
        player = GameObject.FindWithTag("Player").transform;
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer < 0)
        {
            direction *= -1;
            timer = changeTime;
        }
    }

    void FixedUpdate()
    {
        if (player == null) return;

        Vector2 position = rigidbody2d.position;
        Vector2 targetPosition = player.position;
        Vector2 direction = (targetPosition - position).normalized;

        Vector2 newPosition = position + direction * speed * Time.deltaTime;
        rigidbody2d.MovePosition(newPosition);

        // Update animation to reflect direction
        animator.SetFloat("Move X", direction.x);
        animator.SetFloat("Move Y", direction.y);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.gameObject.GetComponent<PlayerController>();
        if (player != null)
        {
            player.ChangeHealth(-1);
        }
    }

    public void Kill()
    {
        if (LogicManager.Instance != null)
        {
            LogicManager.Instance.AddScore(10); // or whatever value you like
        }
        Destroy(gameObject);
    }
}
