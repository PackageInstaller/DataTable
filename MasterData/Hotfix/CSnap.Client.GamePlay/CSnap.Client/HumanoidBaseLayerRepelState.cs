using Animancer;
using Entitas;

namespace CSnap.Client;

public class HumanoidBaseLayerRepelState : IState, IResetable
{
	private HumanoidBaseLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	public HumanoidBaseLayerRepelState Init(HumanoidBaseLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = Fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.25f)
	{
		MotionTransition repel = Parameter.HumanAnimData.GetChaAnim().Repel;
		Parameter.BaseLayer.Play(repel, repel.FadeDuration, FadeMode.NormalizedFromStart);
	}

	public void OnExit()
	{
	}

	public void OnUpdate(float deltaTime)
	{
		CheckStateTransition();
	}

	public bool CheckStateTransition()
	{
		if (!Parameter.bIsRepelState)
		{
			if (!Parameter.bShouldLocomotionStop && !Parameter.bShouldMove)
			{
				Fsm.TransitionState(EHumanoidBaseLayerState.BaseIdle, Parameter.AnimationData.LocomotionStateFadeTime.Locomotion_Idle_InTime);
				Parameter.bShouldLocomotionStart = true;
				return true;
			}
			if (Parameter.bIsFallingState)
			{
				Fsm.TransitionState(EHumanoidBaseLayerState.BaseFalling);
				return true;
			}
			if (Parameter.bShouldLocomotionStart && Parameter.bShouldMove)
			{
				Fsm.TransitionState(EHumanoidBaseLayerState.BaseLocomotionStartState, Parameter.AnimationData.LocomotionStartStateFadeTime.Locomotion_Start_InTime);
				Parameter.bShouldLocomotionStart = true;
				return true;
			}
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseIdle);
			return true;
		}
		return false;
	}

	public void Reset()
	{
	}
}
