using UnityEngine;

public class PlayerAccerelationState : PlayerBaseState
{
    public PlayerAccerelationState(PlayerStateMachine playerStateMachine) : base(playerStateMachine) { }

    private float currentAccelerationTime = 0f;
    private float accelerationTime = 1f;

    public override void Enter()
    {
        currentAccelerationTime = 0f;
    }

    public override void Tick(float deltaTime)
    {
        currentAccelerationTime += deltaTime;

        float accelerationFactor = Mathf.Clamp01(currentAccelerationTime / accelerationTime);
        currentSpeed = PlayerStateMachine.MaxSpeed * PlayerStateMachine.AccelerationCurve.Evaluate(accelerationFactor);

        Move();

        if (movementInput.magnitude < 0.1f)
        {
            PlayerStateMachine.SwitchStateTo(new PlayerIdleState(PlayerStateMachine));
        }
    }

    public override void Exit()
    {

    }

}
