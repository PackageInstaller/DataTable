using System;
using Animancer;
using UnityEngine;

namespace CSnap.Client;

public class GenericUpperBodyAdditiveMontageState : StateBase
{
	private HumanoidFullBodyMontageLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	public MotionTransition montage;

	public AnimancerState montageState;

	public bool isLoop;

	public float duration;

	public Action OnActionEnd;

	private float m_fadeDuration = 0.2f;

	public AvatarMask AvatarMask;

	public GenericUpperBodyAdditiveMontageState Init(HumanoidFullBodyMontageLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public override void OnEnter(float fadeinTime = 0.1f)
	{
		base.OnEnter(fadeinTime);
		if (AvatarMask != null)
		{
			Parameter.UpperBodyLayerAdditive_03.SetMask(AvatarMask);
		}
		montageState = Parameter.UpperBodyLayerAdditive_03.Play(montage, montage.FadeDuration, FadeMode.FromStart);
		montageState.Events.OnEnd = OnActionEnd;
	}

	public override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (!montageState.IsPlaying || (!isLoop && montageState.NormalizedTime >= 1f) || elapsedTime > duration)
		{
			Fsm.TransitionState(EHumanoidFullBodyMontageLayerState.None);
		}
	}

	public override void OnExit()
	{
		Parameter.UpperBodyLayerAdditive_03.SetMask(Fsm.Parameter.AIAnimationData.UpperBodyMask);
		AvatarMask = null;
	}
}
