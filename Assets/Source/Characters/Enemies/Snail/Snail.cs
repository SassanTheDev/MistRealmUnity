using UnityEngine;

public class Snail : MonoBehaviour
{
    [Header("Health bar")]
    public Transform health_bar;
    int health = 2;
    public SpriteRenderer sprite;
    public Animator animator;
    bool is_alive = true;
    public float set_attack_timer = 1f;
    float attack_timer;
    bool is_on_cooldown = false;
    public Transform player;
    public PlayerMovement player_script;
    public float movement_speed = 2f;
    public float detection_range = 5f;
    public float attacking_range = 2f;
    public Rigidbody2D rigid_body;
    private void Start()
    {
        attack_timer = set_attack_timer;
    }
    public void destroySelf()
    {
        Destroy(gameObject);
    }
    public void takeDamge()
    {
        health--;
        health_bar.localPosition -= new Vector3(0.5f, 0, 0);
        health_bar.localScale -= new Vector3(0.5f, 0, 0);
        if (health <= 0)
        {
            is_alive = false;
            animator.SetTrigger("death");
        }
    }
    void attack()
    {
        if(is_alive)
        {
            if (!is_on_cooldown)
            {
                is_on_cooldown = true;
                player_script.takeDamage();
            }
        }

    }
    private void FixedUpdate()
    {
        if(is_alive)
        {
            if (rigid_body.linearVelocity.x < -0.1)
            {
                sprite.flipX = false;
            }
            else if (rigid_body.linearVelocity.x > 0.1)
            {
                sprite.flipX = true;
            }
            float distance_to_player = Vector2.Distance(transform.position, player.position);
            if (distance_to_player < detection_range && distance_to_player > attacking_range)
            {
                animator.SetBool("is_moving", true);
                Vector2 direction = (player.position - transform.position).normalized;
                rigid_body.linearVelocity = new Vector2(direction.x * movement_speed, rigid_body.linearVelocity.y);
            }
            else if (distance_to_player < attacking_range)
            {
                animator.SetTrigger("attack");
                attack();
                rigid_body.linearVelocity = new Vector2(0, rigid_body.linearVelocity.y);
            }
            else if (distance_to_player > detection_range)
            {
                animator.SetBool("is_moving", false);
                rigid_body.linearVelocity = new Vector2(0, rigid_body.linearVelocity.y);
            }
        }
        else
        {
            rigid_body.linearVelocity = new Vector2(0, rigid_body.linearVelocity.y);
        }


    }
    private void Update()
    {
        if(is_on_cooldown)
        {
            attack_timer -= Time.deltaTime;
            if(attack_timer < 0)
            {
                is_on_cooldown = false;
                attack_timer = set_attack_timer;
            }
        }

    }
}
