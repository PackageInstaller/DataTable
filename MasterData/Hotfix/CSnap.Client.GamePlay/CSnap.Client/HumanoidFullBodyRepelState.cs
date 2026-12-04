#define LOG_WARNING
using Animancer;
using CSnap.Core;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class HumanoidFullBodyRepelState : IState, IResetable
{
	private HumanoidFullBodyLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	public HumanoidFullBodyRepelState Init(HumanoidFullBodyLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.25f)
	{
		AnimationClip clip = Parameter.AIAnimationData.Repel;
		if (Parameter.AIAnimationData.Repel == null)
		{
			Log.Warning($"[AIHumanoid]monster {Parameter.mAvatarId}'s Repel is null!");
			clip = Parameter.AIAnimationData.Idle;
		}
		Play(clip, fadeinTime, FadeMode.NormalizedFromStart);
	}

	public void OnUpdate(float deltaTime)
	{
		CheckStateTransition();
	}

	private void Play(AnimationClip clip, float fadeDuration, FadeMode mode)
	{
		Parameter.GPUAnimPlayer.Play(clip, fadeDuration);
	}

	public bool CheckStateTransition()
	{
		if (!Parameter.bIsRepelState)
		{
			Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseIdle);
		}
		return false;
	}

	public void OnExit()
	{
	}

	public void Reset()
	{
	}
}
