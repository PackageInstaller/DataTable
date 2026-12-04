using Animancer;
using Entitas;

namespace CSnap.Client;

public class HumanoidFullBodyMontageStunState : IState, IResetable
{
	private HumanoidFullBodyMontageLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	public HumanoidFullBodyMontageStunState Init(HumanoidFullBodyMontageLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = Fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.25f)
	{
		Parameter.FullBodyMontageLayer_01.Play(Parameter.HumanAnimData.GetWeaponAndChaAnim().Stun, fadeinTime, FadeMode.NormalizedFromStart);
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
		if (!Parameter.bIsStun)
		{
			Fsm.TransitionState(EHumanoidFullBodyMontageLayerState.None);
			return true;
		}
		return false;
	}

	public void Reset()
	{
	}
}
