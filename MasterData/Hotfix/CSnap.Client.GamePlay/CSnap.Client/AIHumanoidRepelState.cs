#define LOG_WARNING
using Animancer;
using CSnap.Core;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class AIHumanoidRepelState : IState, IResetable
{
	private HumanoidBaseLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	public AIHumanoidRepelState Init(HumanoidBaseLayerFSM _fsm)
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
		Parameter.BaseLayer.Play(clip, fadeinTime, FadeMode.NormalizedFromStart);
	}

	public void OnUpdate(float deltaTime)
	{
		CheckStateTransition();
	}

	public bool CheckStateTransition()
	{
		if (!Parameter.bIsRepelState)
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseIdle);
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
