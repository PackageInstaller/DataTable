using System;
using Animancer;

namespace CSnap.Client;

public class GenericUpperBodyMontageState : StateBase
{
	private HumanoidFullBodyMontageLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	public MotionTransition montage;

	public AnimancerState montageState;

	public bool isLoop;

	public float duration;

	public Action OnActionEnd;

	private float m_fadeDuration = 0.2f;

	public GenericUpperBodyMontageState Init(HumanoidFullBodyMontageLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public override void OnEnter(float fadeinTime = 0f)
	{
		base.OnEnter(fadeinTime);
		montageState = Parameter.UpperBodyMontageLayer_01.Play(montage, montage.FadeDuration, FadeMode.FromStart);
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
		Parameter.UpperBodyMontageLayer_01?.StartFade(0f, m_fadeDuration);
		Parameter.UpperBodyMontageLayer_02?.StartFade(0f, m_fadeDuration);
		Parameter.UpperBodyMontageLayer_03?.StartFade(0f, m_fadeDuration);
	}
}
