using Entitas;

namespace CSnap.Client;

public class HumanoidFullBodyMontageCasualState : IState, IResetable
{
	private HumanoidFullBodyMontageLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	public HumanoidFullBodyMontageCasualState Init(HumanoidFullBodyMontageLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = Fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.25f)
	{
	}

	public void OnExit()
	{
	}

	public void OnUpdate(float deltaTime)
	{
		CheckStateTransition();
	}

	public bool CheckStateTransition()
	{
		if (!Parameter.bCasual)
		{
			Fsm.TransitionState(EHumanoidFullBodyMontageLayerState.None);
		}
		return false;
	}

	public void Reset()
	{
	}
}
