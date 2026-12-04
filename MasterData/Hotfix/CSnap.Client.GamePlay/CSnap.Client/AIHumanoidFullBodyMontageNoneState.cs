using Entitas;

namespace CSnap.Client;

public class AIHumanoidFullBodyMontageNoneState : IState, IResetable
{
	private HumanoidFullBodyMontageLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	public float FadeDuration = 0.2f;

	private float m_CacheFadeSpeed;

	public AIHumanoidFullBodyMontageNoneState Init(HumanoidFullBodyMontageLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.25f)
	{
		Parameter.OverridableFullBodyMontageLayer_01?.StartFade(0f, FadeDuration);
	}

	public void OnUpdate(float deltaTime)
	{
	}

	public void OnExit()
	{
	}

	public void Reset()
	{
	}
}
