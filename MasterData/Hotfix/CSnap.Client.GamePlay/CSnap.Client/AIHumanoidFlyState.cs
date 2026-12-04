using Animancer;

namespace CSnap.Client;

public class AIHumanoidFlyState : AIHumanoidBaseState
{
	private AnimancerState jumpEnd;

	public new AIHumanoidFlyState Init(HumanoidBaseLayerFSM fsm)
	{
		base.Init(fsm);
		return this;
	}

	public override void OnEnter(float fadeinTime = 0.25f)
	{
		AnimancerState animancerState = parameter.BaseLayer.Play(parameter.AIAnimationData.JumpStart, fadeinTime);
		if (parameter.AnimationEvent != null)
		{
			parameter.AnimationEvent.OnAnimationState(2);
		}
		animancerState.Events.OnEnd = () =>
		{
			if (parameter.AnimationEvent != null)
			{
				parameter.AnimationEvent.OnAnimationStateEnd(2);
				parameter.AnimationEvent.OnAnimationState(3);
			}
			parameter.BaseLayer.Play(parameter.AIAnimationData.FlyLoop);
		};
	}

	public override void OnExit()
	{
		jumpEnd = null;
		if (parameter.AnimationEvent != null)
		{
			parameter.AnimationEvent.OnAnimationStateEnd(3);
			parameter.AnimationEvent.OnAnimationStateEnd(2);
		}
	}

	protected override bool CheckTransition()
	{
		if (parameter.bIsFlying)
		{
			return false;
		}
		if (!parameter.bShouldMove)
		{
			fsm.TransitionState(EHumanoidBaseLayerState.BaseIdle);
		}
		else
		{
			fsm.TransitionState(EHumanoidBaseLayerState.BaseLocomotion);
		}
		return true;
	}

	protected override void UpdateBaseLayer()
	{
		if (parameter.bIsLanding && jumpEnd == null)
		{
			jumpEnd = parameter.AnimancerComponent.Play(parameter.AIAnimationData.JumpEnd);
		}
	}
}
