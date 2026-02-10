
using UnityEngine;

public class PlayerStateMachine : StateMachine
{
    public AnimationCurve AccelerationCurve;
    public AnimationCurve DecelerationCurve;

    [HideInInspector] public CharacterController CharacterController;

    public float MaxSpeed = 5f;

    public static PlayerStateMachine Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        SwitchStateTo(new PlayerIdleState(this));
    }
}
