using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class HumanoidAdditiveUpperBodyNoneState : IState, IResetable
{
	private HumanoidAdditiveUpperBodyLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	public HumanoidAdditiveUpperBodyNoneState Init(HumanoidAdditiveUpperBodyLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.25f)
	{
		if (!CheckStateTransition())
		{
			Parameter.UpperBodyLayerAdditive_03?.StartFade(0f, fadeinTime);
		}
	}

	public void OnUpdate(float deltaTime)
	{
		CheckStateTransition();
	}

	public void OnExit()
	{
	}

	public bool CheckStateTransition()
	{
		if (Mathf.Abs(Parameter.rotateAnglePerSecAvg) >= 0.01f && Parameter.AirState == EAirState.Grounded)
		{
			Fsm.TransitionState(EHumanoidAdditiveUpperBodyLayerState.Rotate);
			return true;
		}
		return false;
	}

	public void Reset()
	{
	}
}
