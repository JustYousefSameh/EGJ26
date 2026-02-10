public class PlayerIdleState : PlayerBaseState
{
    public PlayerIdleState(PlayerStateMachine playerStateMachine) : base(playerStateMachine) { }

    public override void Enter()
    {

    }

    public override void Exit()
    {

    }

    public override void Tick(float deltaTime)
    {
        if (movementInput.magnitude > 0.1f)
        {
            PlayerStateMachine.SwitchStateTo(new PlayerAccerelationState(PlayerStateMachine));
        }
    }
}
