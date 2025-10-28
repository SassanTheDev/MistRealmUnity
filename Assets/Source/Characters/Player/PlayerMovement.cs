using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    public int health = 10;
    public Slider health_bar_slider;
    [Header("Animation")]
    public SpriteRenderer sprite;
    public Animator animator;

    [Header("Ground check")]
    public Transform ground_check_pos;
    public Vector2 ground_check_size = new Vector2(0.5f, 0.5f);
    public LayerMask ground_layer;

    [Header("Attacking")]
    public float set_attack_cooldown_timer = 0.5f;
    float attack_cooldown_timer;
    bool is_on_cooldown = false;
    public Transform attack_range_pos;
    public Vector2 attack_range_size = new Vector2(2.2f, 4f);
    public LayerMask enemy_layer;

    [Header("Movement")]
    public Rigidbody2D rigid_body;
    public float movement_speed = 5f;
    float horizontal_movement_axis;

    [Header("Jumping")]
    public float jump_force = 10f;

    private void Start()
    {
        attack_cooldown_timer = set_attack_cooldown_timer;
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawCube(ground_check_pos.position, ground_check_size);
    }
    private bool isGrounded()
    {
        return Physics2D.OverlapBox(ground_check_pos.position, ground_check_size, 0f, ground_layer);
    }
    public void move(InputAction.CallbackContext context)
    {
        horizontal_movement_axis = context.ReadValue<Vector2>().x;   
    }

    public void jump(InputAction.CallbackContext context)
    {
        if(isGrounded())
        {
            if (context.performed)
            {
                rigid_body.linearVelocity = new Vector2(rigid_body.linearVelocity.x, jump_force);
                animator.SetTrigger("jump");
            }
        }

    }

    public void takeDamage()
    {
        health--;
        health_bar_slider.value = health;
        if(health == 0)
        {
            SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().name);
        }
    }
    public void attack(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            if(!is_on_cooldown)
            {
                is_on_cooldown = true;
                animator.SetTrigger("attack");
                Collider2D[] enemies_hit = Physics2D.OverlapBoxAll(attack_range_pos.position, attack_range_size, 0f, enemy_layer);
                foreach (Collider2D enemy in enemies_hit)
                {
                    enemy.GetComponent<Snail>().takeDamge();
                }
            }
        }

    }
    private void FixedUpdate()
    {
        if(horizontal_movement_axis > 0)
        {
            sprite.flipX = false;
            attack_range_pos.localPosition = new Vector3(1.5f,0f,0f);
        }
        else if(horizontal_movement_axis < 0)
        {
            sprite.flipX = true;
            attack_range_pos.localPosition = new Vector3(-1.5f, 0f, 0f);
        }
            rigid_body.linearVelocity = new Vector2(horizontal_movement_axis * movement_speed, rigid_body.linearVelocity.y);
    }

    private void Update()
    {
        if(is_on_cooldown)
        {
            attack_cooldown_timer -= Time.deltaTime;
            if(attack_cooldown_timer < 0)
            {
                is_on_cooldown = false;
                attack_cooldown_timer = set_attack_cooldown_timer;
            }

        }
        animator.SetFloat("y_velocity", rigid_body.linearVelocity.y);
        animator.SetFloat("magnitude", rigid_body.linearVelocity.magnitude);
    }
}