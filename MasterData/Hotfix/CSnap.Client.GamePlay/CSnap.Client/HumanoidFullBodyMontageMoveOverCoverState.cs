using Animancer;
using BoBo.CharacterControllerFramework;
using Entitas;

namespace CSnap.Client;

public class HumanoidFullBodyMontageMoveOverCoverState : IState, IResetable
{
	private HumanoidFullBodyMontageLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	private AnimancerState MoveOverCoverState;

	public HumanoidFullBodyMontageMoveOverCoverState Init(HumanoidFullBodyMontageLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.25f)
	{
		Parameter.IKController?.SetFootIkOpenState(newState: false);
		if (Parameter.VaultActionType == EVaultActionType.Vault_LeftHand)
		{
			MoveOverCoverState = Parameter.FullBodyMontageLayer_01.Play(Parameter.AnimationData.HumanoidMoveOverL, 0.2f, FadeMode.NormalizedFromStart);
		}
		else
		{
			MoveOverCoverState = Parameter.FullBodyMontageLayer_01.Play(Parameter.AnimationData.HumanoidMoveOverR, 0.2f, FadeMode.NormalizedFromStart);
		}
	}

	public void OnUpdate(float deltaTime)
	{
		if (!CheckStateTransition() && !MoveOverCoverState.IsPlaying)
		{
			Fsm.TransitionState(EHumanoidFullBodyMontageLayerState.None);
		}
	}

	public void OnExit()
	{
	}

	public bool CheckStateTransition()
	{
		if (!Parameter.bIsMoveOverCover)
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
