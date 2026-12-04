using Animancer;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class HumanoidFullBodyMontageDeathState : IState, IResetable
{
	private AnimancerState deathState;

	private HumanoidFullBodyMontageLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	public HumanoidFullBodyMontageDeathState Init(HumanoidFullBodyMontageLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.25f)
	{
		Parameter.IKController?.SetFootIkOpenState(Parameter.AnimationData.IkSetting.DieState_IKSetting);
		TryPlayDeathAnim(onEnter: true);
	}

	private void TryPlayDeathAnim(bool onEnter)
	{
		Parameter.AnimancerComponent.Stop();
		MixerTransition2D currentDeathAnim = AnimCommonUtil.GetCurrentDeathAnim(Parameter);
		if (currentDeathAnim != null && currentDeathAnim.IsValid)
		{
			deathState = Parameter.FullBodyMontageLayer_01.Play(currentDeathAnim, 0f);
			if (deathState is MixerState<Vector2> mixerState)
			{
				mixerState.Parameter = new Vector2(Parameter.deathAnimInfo.DeathAnimDir.x, Parameter.deathAnimInfo.DeathAnimDir.z);
			}
			if (Parameter.bIsDieStateOnInit)
			{
				deathState.MoveTime(1f, normalized: true);
			}
			Parameter.IKController?.SetFootIkOpenState(newState: false);
		}
	}

	public void OnUpdate(float deltaTime)
	{
		if (!Parameter.bIsDead)
		{
			Fsm.TransitionState(EHumanoidFullBodyMontageLayerState.Resurrected);
		}
		else if (deathState == null || !deathState.IsValid || deathState.IsStopped || !deathState.Layer.IsAnyStatePlaying())
		{
			TryPlayDeathAnim(onEnter: false);
		}
	}

	public void OnExit()
	{
		if (deathState != null)
		{
			deathState.Stop();
			deathState = null;
		}
	}

	public void Reset()
	{
		deathState = null;
	}
}
