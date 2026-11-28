using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] float speed = 0.1f;
    [SerializeField] float rotate = 2f;
    [SerializeField] float boostSpeed = 10f;
    [SerializeField] float regularSpeed = 5f;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Boost"))
        {
            speed = boostSpeed;
            Destroy(collision.gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        speed = regularSpeed;

    }

    void Update()
    {
        float move = 0f; float arrow = 0f;
        if (Keyboard.current.wKey.isPressed)
        {
            move = -1f;


        }
        if (Keyboard.current.aKey.isPressed)
        {
            arrow = -1f;


        }
        if (Keyboard.current.sKey.isPressed)
        {
            move = 1f;


        }
        if (Keyboard.current.dKey.isPressed)
        {
            arrow = 1f;


        }

        float steerSpeed = arrow * rotate * Time.deltaTime,

            
            moveAmount = move * speed * Time.deltaTime;
        transform.Rotate(0, 0, steerSpeed);
        transform.Translate(0, moveAmount, 0);


        //float moveX = 0f;
        //float moveY = 0f;

        //if (Keyboard.current.wKey.isPressed) moveY = 1f;
        //if (Keyboard.current.sKey.isPressed) moveY = -1f;
        //if (Keyboard.current.aKey.isPressed) moveX = -1f;
        //if (Keyboard.current.dKey.isPressed) moveX = 1f;

        //Vector2 direction = new Vector2(moveX, moveY).normalized;

        //if (direction != Vector2.zero)
        //{

        //    transform.Translate(direction * speed * Time.deltaTime, Space.World);


        //    float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        //    transform.rotation = Quaternion.Euler(0, 0, angle + 90f);
        //}


    }
}
