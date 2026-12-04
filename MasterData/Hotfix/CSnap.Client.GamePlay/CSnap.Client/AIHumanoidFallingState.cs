using Animancer;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class AIHumanoidFallingState : IState, IResetable
{
	private HumanoidBaseLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	private EAirState LastAirState;

	private AnimancerState LandState;

	public AIHumanoidFallingState Init(HumanoidBaseLayerFSM _fsm)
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
			Fsm.TransitionState(EHumanoidBaseLayerState.Fly, 0f);
			return true;
		}
		if (Parameter.AirState == EAirState.Grounded || Parameter.bAirStateIsLanding)
		{
			if (Parameter.bIsRepelState)
			{
				Fsm.TransitionState(EHumanoidBaseLayerState.BaseRepel);
				return true;
			}
			if (Parameter.bIsStun)
			{
				Fsm.TransitionState(EHumanoidBaseLayerState.BaseStun);
				return true;
			}
			if (Parameter.bShouldMove)
			{
				Fsm.TransitionState(EHumanoidBaseLayerState.BaseLocomotion, 0.3f);
			}
			if (!Parameter.bShouldMove)
			{
				Fsm.TransitionState(EHumanoidBaseLayerState.BaseIdle, 0.3f);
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
