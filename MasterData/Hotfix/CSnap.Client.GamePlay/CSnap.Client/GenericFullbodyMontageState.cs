using System;
using Animancer;

namespace CSnap.Client;

public class GenericFullbodyMontageState : StateBase
{
	private HumanoidFullBodyMontageLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	public MotionTransition montage;

	public AnimancerState montageState;

	public bool isLoop;

	public float duration;

	private float m_fadeDuration = 0.2f;

	public Action OnActionEnd;

	public bool WontExit;

	public uint mEntityID;

	public GenericFullbodyMontageState Init(HumanoidFullBodyMontageLayerFSM _fsm, uint EntityID)
	{
		mEntityID = EntityID;
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public override void OnEnter(float fadeinTime = 0f)
	{
		base.OnEnter(fadeinTime);
		montageState = Parameter.FullBodyMontageLayer_01.Play(montage, montage.FadeDuration, FadeMode.FromStart);
		montageState.Events.OnEnd = OnActionEnd;
	}

	public override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (!Parameter.bIsDead && !WontExit && (!montageState.IsPlaying || (!isLoop && montageState.NormalizedTime >= 1f) || elapsedTime > duration))
		{
			Fsm.TransitionState(EHumanoidFullBodyMontageLayerState.None);
		}
	}

	public override void OnExit()
	{
		if (!WontExit && Parameter != null)
		{
			Parameter?.FullBodyMontageLayer_01?.StartFade(0f, m_fadeDuration);
			Parameter?.FullBodyMontageLayer_02?.StartFade(0f, m_fadeDuration);
			Parameter?.FullBodyMontageLayer_03?.StartFade(0f, m_fadeDuration);
		}
	}
}
