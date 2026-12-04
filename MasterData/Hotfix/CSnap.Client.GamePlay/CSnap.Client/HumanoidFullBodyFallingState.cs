using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class HumanoidFullBodyFallingState : IState, IResetable
{
	private HumanoidFullBodyLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	private EAirState LastAirState;

	public HumanoidFullBodyFallingState Init(HumanoidFullBodyLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.05f)
	{
		LastAirState = EAirState.Grounded;
	}

	public void OnUpdate(float deltaTime)
	{
		if (!CheckTransition())
		{
			UpdateBaseLayer();
		}
	}

	public void OnExit()
	{
	}

	public bool CheckTransition()
	{
		if (Parameter.bIsFlying)
		{
			Fsm.TransitionState(EHumanoidFullBodyLayerState.Fly, 0f);
			return true;
		}
		if (Parameter.AirState == EAirState.Grounded || Parameter.bAirStateIsLanding)
		{
			if (Parameter.bIsRepelState)
			{
				Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseRepel);
				return true;
			}
			if (Parameter.bIsStun)
			{
				Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseStun);
				return true;
			}
			if (Parameter.bShouldMove)
			{
				Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseLocomotion, 0.3f);
			}
			if (!Parameter.bShouldMove)
			{
				Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseIdle, 0.3f);
			}
			return true;
		}
		return false;
	}

	public void UpdateBaseLayer()
	{
	}

	public void Reset()
	{
	}
}
