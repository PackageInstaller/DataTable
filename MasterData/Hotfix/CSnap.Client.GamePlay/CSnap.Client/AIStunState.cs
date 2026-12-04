using Animancer;
using Entitas;

namespace CSnap.Client;

public class AIStunState : IState, IResetable
{
	private HumanoidBaseLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	private AnimancerState currentState;

	private float startLength;

	private float endLength;

	private float fadeDuration = 0.1f;

	private float stunDuration;

	private float playEndTime;

	private bool looping;

	private float time;

	public AIStunState Init(HumanoidBaseLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.25f)
	{
		if (Parameter.AIAnimationData.StunLoopClip == null)
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseIdle);
			return;
		}
		looping = false;
		time = 0f;
		if (Parameter.AIAnimationData.StunStartClip != null)
		{
			currentState = Parameter.BaseLayer.Play(Parameter.AIAnimationData.StunStartClip, fadeDuration);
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
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseIdle, fadeDuration);
		}
		else if (currentState != null)
		{
			UpdateStunInfo();
			if (time > startLength)
			{
				currentState = Parameter.BaseLayer.Play(Parameter.AIAnimationData.StunLoopClip, fadeDuration);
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

	public void OnExit()
	{
	}

	public void Reset()
	{
	}
}
