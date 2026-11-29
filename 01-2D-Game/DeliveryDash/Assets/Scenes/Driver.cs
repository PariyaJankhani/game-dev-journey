using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] float speed = 0.1f;
    [SerializeField] float rotate = 2f;
    [SerializeField] float boostSpeed = 10f;
    [SerializeField] float regularSpeed = 5f;
    [SerializeField] TMP_Text boostText;



    private void Start()
    {
        boostText.gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Boost"))
        {
            speed = boostSpeed;
            boostText.gameObject.SetActive(true);
            Destroy(collision.gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        speed = regularSpeed;
        boostText.gameObject.SetActive(false);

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




    }
}
