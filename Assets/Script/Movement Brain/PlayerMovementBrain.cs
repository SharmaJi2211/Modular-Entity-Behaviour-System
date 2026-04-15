using UnityEngine;
using UnityEngine.InputSystem;

// Reads input and sends the direction
public class PlayerBrain : CharacterComponent
{
    // Drag input action mapping here 
    [SerializeField] InputActionReference inputActionReference;

    // Stores reference to movement script
    CharacterMovement characterMovement;

    public override void Initialize(Character character)
    {
        base.Initialize(character);

        // Gets the characterMovement compnent from same Game Object
        characterMovement = GetComponent<CharacterMovement>();
    }

    // Calls when game object becomes active, enables the script
    void OnEnable()
    {
        inputActionReference.action.Enable();                       // Starts listening to input
        inputActionReference.action.performed += OnMove;
        inputActionReference.action.canceled += OnMove;
    }
    
    // Calls when game object becomes inactive, disables the script
    void OnDisable()
    {
        inputActionReference.action.Disable();
        inputActionReference.action.performed -= OnMove;
        inputActionReference.action.canceled -= OnMove;
    }

    // Runs when input happens
    void OnMove(InputAction.CallbackContext context)
    {
        Vector2 inputVector = context.ReadValue<Vector2>();
        Vector3 dir = new Vector3(inputVector.x, 0, inputVector.y);

        characterMovement.SetDirection(dir);
    }
}
