using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float torqueAmount = 1f;
    InputAction moveAction;
    Rigidbody2D myRigibody2D;
   
    void Start()
    {
        moveAction = InputSystem.actions["Move"];
        myRigibody2D = GetComponent<Rigidbody2D>();
    }

    
    void Update()
    {
        Vector2 moveInput = moveAction.ReadValue<Vector2>();
        if(moveInput.x < 0)
        {
            myRigibody2D.AddTorque(torqueAmount);
        }
        else if (moveInput.x > 0)
        {
            myRigibody2D.AddTorque(-torqueAmount);
        }

    }
}
