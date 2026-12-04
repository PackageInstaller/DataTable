using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class HumanoidFullBodyMontageNoneState : IState, IResetable
{
	private HumanoidFullBodyMontageLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	public HumanoidFullBodyMontageNoneState Init(HumanoidFullBodyMontageLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.25f)
	{
		Parameter.OverridableFullBodyMontageLayer_01.StartFade(0f, 0.05f);
		Parameter.FullBodyMontageLayer_01.StartFade(0f, fadeinTime);
		Parameter.FullBodyMontageLayer_02.StartFade(0f, fadeinTime);
		Parameter.FullBodyMontageLayer_03.StartFade(0f, fadeinTime);
		Parameter.UpperBodyMontageLayer_01?.StartFade(0f, fadeinTime);
		Parameter.UpperBodyMontageLayer_02?.StartFade(0f, fadeinTime);
		Parameter.UpperBodyMontageLayer_03?.StartFade(0f, fadeinTime);
		Parameter.FullBodyMontageAdditiveLayer_01?.StartFade(0f, fadeinTime);
		Parameter.FullBodyMontageAdditiveLayer_02?.StartFade(0f, fadeinTime);
		Parameter.FullBodyMontageAdditiveLayer_03?.StartFade(0f, fadeinTime);
		Parameter.UpperBodyLayerAdditive_01?.StartFade(0f, fadeinTime);
		Parameter.UpperBodyLayerAdditive_02?.StartFade(0f, fadeinTime);
		Parameter.UpperBodyLayerAdditive_03?.StartFade(0f, fadeinTime);
	}

	public void OnUpdate(float deltaTime)
	{
		CheckStateTransition();
	}

	public void OnExit()
	{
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
		if (Parameter.MoveState == EMoveState.VaultMove)
		{
			Fsm.TransitionState(EHumanoidFullBodyMontageLayerState.Vault);
			return true;
		}
		return false;
	}

	public void Reset()
	{
	}
}
