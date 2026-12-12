using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float torqueAmount = 1f;
    [SerializeField] float baseSpeed = 20f;
    [SerializeField] float boostSpeed = 50f;
    InputAction moveAction;
    Rigidbody2D myRigibody2D;
    SurfaceEffector2D surfaceEffector2D;
    Vector2 moveInput;


    void Start()
    {
        moveAction = InputSystem.actions["Move"];
        myRigibody2D = GetComponent<Rigidbody2D>();
        surfaceEffector2D = FindFirstObjectByType<SurfaceEffector2D>();
    }

    
    void Update()
    {
        RotatePlayer();
        BoostPlayer();

    }

    void RotatePlayer()
    {

        moveInput = moveAction.ReadValue<Vector2>();
        if (moveInput.x < 0)
        {
            myRigibody2D.AddTorque(torqueAmount);
        }
        else if (moveInput.x > 0)
        {
            myRigibody2D.AddTorque(-torqueAmount);
        }
    }

    void BoostPlayer()
    {
        if (moveInput.y > 0)
        {
            surfaceEffector2D.speed = boostSpeed;
        }
        else
        {
            surfaceEffector2D.speed = baseSpeed;
        }

    }
}
