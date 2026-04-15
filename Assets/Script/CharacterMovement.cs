using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterMovement : CharacterComponent
{
    [SerializeField] float moveSpeed = 5f;

    CharacterController controller;
    Vector3 direction;

    public override void Initialize(Character character)
    {
        base.Initialize(character);
        controller = GetComponent<CharacterController>();
    }

    public void SetDirection(Vector3 dir)
    {
        direction = dir;
    }

    void Update()
    {
        if (direction == Vector3.zero) return;

        controller.Move(direction * moveSpeed * Time.deltaTime);
    }

    
}
