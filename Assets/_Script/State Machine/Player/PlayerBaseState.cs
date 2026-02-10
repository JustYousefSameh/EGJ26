using UnityEngine;
using UnityEngine.InputSystem;

public abstract class PlayerBaseState : State
{
    private PlayerStateMachine playerStateMachine;

    protected PlayerStateMachine PlayerStateMachine => playerStateMachine;

    protected Vector2 movementInput;
    protected float currentSpeed;

    protected void Move()
    {
        Vector3 moveDirection = new Vector3(movementInput.x, 0, movementInput.y).normalized;
        playerStateMachine.CharacterController.Move(currentSpeed * Time.deltaTime * moveDirection);
    }

    public PlayerBaseState(PlayerStateMachine playerStateMachine)
    {
        this.playerStateMachine = playerStateMachine;
    }

}
