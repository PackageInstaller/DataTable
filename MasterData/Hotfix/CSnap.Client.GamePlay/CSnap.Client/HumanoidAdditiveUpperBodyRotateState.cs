using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class HumanoidAdditiveUpperBodyRotateState : IState, IResetable
{
	private HumanoidAdditiveUpperBodyLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	public HumanoidAdditiveUpperBodyRotateState Init(HumanoidAdditiveUpperBodyLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.25f)
	{
		Fsm.OwnerFSM.BoneLeanController.SetRotateLeanActive(enabled: true);
	}

	public void OnUpdate(float deltaTime)
	{
		CheckStateTransition();
	}

	public void OnLateUpdate(float deltaTime)
	{
	}

	public void OnFixedUpdate(float deltaTime)
	{
	}

	public void OnExit()
	{
		Fsm.OwnerFSM.BoneLeanController.SetRotateLeanActive(enabled: false);
	}

	public bool CheckStateTransition()
	{
		if (Mathf.Abs(Parameter.rotateAnglePerSecAvg) < 0.01f)
		{
			Fsm.TransitionState(EHumanoidAdditiveUpperBodyLayerState.None);
			return true;
		}
		return false;
	}

	public void Reset()
	{
	}
}
