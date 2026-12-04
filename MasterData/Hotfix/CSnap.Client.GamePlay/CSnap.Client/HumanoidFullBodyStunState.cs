using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class HumanoidFullBodyStunState : IState, IResetable
{
	private HumanoidFullBodyLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	private float startLength;

	private float endLength;

	private float fadeDuration = 0.1f;

	private float stunDuration;

	private float playEndTime;

	private bool looping;

	private float time;

	private AnimationClip m_CurTrans;

	public HumanoidFullBodyStunState Init(HumanoidFullBodyLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.25f)
	{
		Reset();
		if (Parameter.AIAnimationData.StunLoopClip == null)
		{
			Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseIdle);
			return;
		}
		looping = false;
		time = 0f;
		if (Parameter.AIAnimationData.StunStartClip != null)
		{
			Play(Parameter.AIAnimationData.StunStartClip, fadeDuration);
		}
	}

	private void UpdateStunInfo()
	{
		stunDuration = Parameter.StunDuration;
		startLength = ((Parameter.AIAnimationData.StunStartClip != null) ? Parameter.AIAnimationData.StunStartClip.length : 0f);
		endLength = ((Parameter.AIAnimationData.StunEndClip != null) ? Parameter.AIAnimationData.StunEndClip.length : float.MaxValue);
		if (stunDuration > startLength)
		{
			if (stunDuration - startLength < endLength)
			{
				playEndTime = startLength;
			}
			else
			{
				playEndTime = stunDuration - endLength;
			}
		}
		else
		{
			playEndTime = float.MaxValue;
		}
	}

	public void OnUpdate(float deltaTime)
	{
		if (!Parameter.bIsStun)
		{
			Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseIdle, fadeDuration);
		}
		else if (!(m_CurTrans == null))
		{
			UpdateStunInfo();
			if (time > startLength)
			{
				Play(Parameter.AIAnimationData.StunLoopClip, fadeDuration);
			}
			time += deltaTime;
		}
	}

	public void OnLateUpdate(float deltaTime)
	{
	}

	public void OnFixedUpdate(float deltaTime)
	{
	}

	private void Play(AnimationClip clip, float fadeOutTime)
	{
		m_CurTrans = clip;
		Parameter.GPUAnimPlayer.Play(clip, fadeOutTime);
	}

	public void OnExit()
	{
		Reset();
	}

	public void Reset()
	{
		m_CurTrans = null;
	}
}
