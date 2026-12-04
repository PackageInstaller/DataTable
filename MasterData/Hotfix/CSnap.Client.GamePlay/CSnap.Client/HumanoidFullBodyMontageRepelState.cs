using Animancer;
using Entitas;

namespace CSnap.Client;

public class HumanoidFullBodyMontageRepelState : IState, IResetable
{
	private HumanoidFullBodyMontageLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	public HumanoidFullBodyMontageRepelState Init(HumanoidFullBodyMontageLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = Fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.25f)
	{
		MotionTransition repel = Parameter.HumanAnimData.GetChaAnim().Repel;
		Parameter.FullBodyMontageLayer_01.Play(repel, repel.FadeDuration, FadeMode.NormalizedFromStart);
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
		if (Parameter.bIsDead)
		{
			Fsm.TransitionState(EHumanoidFullBodyMontageLayerState.Death);
			return true;
		}
		if (Parameter.bIsStun)
		{
			Fsm.TransitionState(EHumanoidFullBodyMontageLayerState.Stun);
			return true;
		}
		if (!Parameter.bIsRepelState)
		{
			Fsm.TransitionState(EHumanoidFullBodyMontageLayerState.None);
		}
		return false;
	}

	public void Reset()
	{
	}
}
