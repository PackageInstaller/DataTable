using Animancer;
using Entitas;

namespace CSnap.Client;

public class HumanoidFullBodyFlyState : IState, IResetable
{
	protected HumanoidFullBodyLayerFSM fsm;

	protected HumanoidFsmParameter parameter;

	private bool jumpEnd;

	private MotionTransition m_CurTrans;

	public HumanoidFullBodyFlyState Init(HumanoidFullBodyLayerFSM fsm)
	{
		this.fsm = fsm;
		parameter = fsm.Parameter;
		return this;
	}

	private void Play(MotionTransition trans, float fadeOutTime)
	{
		m_CurTrans = trans;
		parameter.GPUAnimPlayer.Play(trans, fadeOutTime);
	}

	public void OnEnter(float fadeinTime = 0.25f)
	{
		jumpEnd = false;
		Play(parameter.AIAnimationData.JumpStart, fadeinTime);
		if (parameter.AnimationEvent != null)
		{
			parameter.AnimationEvent.OnAnimationState(2);
		}
		parameter.GPUAnimPlayer.OnEnd = () =>
		{
			if (parameter.AnimationEvent != null)
			{
				parameter.AnimationEvent.OnAnimationStateEnd(2);
				parameter.AnimationEvent.OnAnimationState(3);
			}
			parameter.BaseLayer.Play(parameter.AIAnimationData.FlyLoop);
		};
	}

	public void OnExit()
	{
		jumpEnd = false;
		if (parameter.AnimationEvent != null)
		{
			parameter.AnimationEvent.OnAnimationStateEnd(3);
			parameter.AnimationEvent.OnAnimationStateEnd(2);
		}
	}

	protected bool CheckTransition()
	{
		if (parameter.bIsFlying)
		{
			return false;
		}
		if (!parameter.bShouldMove)
		{
			fsm.TransitionState(EHumanoidFullBodyLayerState.BaseIdle);
		}
		else
		{
			fsm.TransitionState(EHumanoidFullBodyLayerState.BaseLocomotion);
		}
		return true;
	}

	protected void UpdateBaseLayer()
	{
		if (parameter.bIsLanding && !jumpEnd)
		{
			Play(parameter.AIAnimationData.JumpEnd, 0f);
			jumpEnd = true;
		}
	}

	public virtual void OnUpdate(float deltaTime)
	{
		if (!CheckTransition())
		{
			UpdateBaseLayer();
		}
	}

	public void Reset()
	{
	}
}
