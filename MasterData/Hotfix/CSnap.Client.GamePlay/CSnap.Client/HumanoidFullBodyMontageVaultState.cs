using Animancer;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class HumanoidFullBodyMontageVaultState : IState, IResetable
{
	private HumanoidFullBodyMontageLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	private AnimancerState VaultState;

	public HumanoidFullBodyMontageVaultState Init(HumanoidFullBodyMontageLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.25f)
	{
		Parameter.IKController?.SetFootIkOpenState(newState: false);
		MatchTargetWeightMask weightMask = new MatchTargetWeightMask(Vector3.one, 0f);
		Parameter.AnimancerComponent.Animator.MatchTarget(Parameter.AnimancerComponent.transform.position, Parameter.AnimancerComponent.transform.rotation, AvatarTarget.RightHand, weightMask, 0f);
		VaultState = Parameter.FullBodyMontageLayer_01.Play(Parameter.HumanAnimData.GetWeaponAndChaAnim().Vault, 0.2f, FadeMode.NormalizedFromStart);
	}

	public void OnUpdate(float deltaTime)
	{
		if (!CheckStateTransition() && !VaultState.IsPlaying)
		{
			Fsm.TransitionState(EHumanoidFullBodyMontageLayerState.None);
		}
	}

	public void OnExit()
	{
		Parameter.AnimancerComponent.Animator.InterruptMatchTarget();
	}

	public bool CheckStateTransition()
	{
		if (Parameter.MoveState != EMoveState.VaultMove)
		{
			Fsm.TransitionState(EHumanoidFullBodyMontageLayerState.None);
			return true;
		}
		return false;
	}

	public void Reset()
	{
		VaultState = null;
	}
}
