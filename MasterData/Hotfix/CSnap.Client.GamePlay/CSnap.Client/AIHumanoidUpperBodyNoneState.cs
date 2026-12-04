using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class AIHumanoidUpperBodyNoneState : IState, IResetable
{
	private HumanoidUpperBodyLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	private float m_fadeDuration = 0.2f;

	public AIHumanoidUpperBodyNoneState Init(HumanoidUpperBodyLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.25f)
	{
		Parameter.UpperBodyLayer?.StartFade(0f, m_fadeDuration);
		Parameter.UpperBodyLayerAdditive_01?.StartFade(0f, m_fadeDuration);
		Parameter.UpperBodyLayerAdditive_02?.StartFade(0f, m_fadeDuration);
		Parameter.UpperBodyLayerAdditive_03?.StartFade(0f, m_fadeDuration);
	}

	public void OnUpdate(float deltaTime)
	{
		if (Parameter.AimState == EAnimAimState.Aim || Parameter.bIsFireOrEnterADSState)
		{
			Fsm.TransitionState(EHumanoidUpperBodyLayerState.Transition, 0f);
		}
		else if (Parameter.bIsReloadState)
		{
			Fsm.TransitionState(EHumanoidUpperBodyLayerState.Reload);
		}
	}

	public void OnExit()
	{
	}

	public void Reset()
	{
	}
}
