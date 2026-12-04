using Animancer;
using Entitas;

namespace CSnap.Client;

public class HumanoidUpperBodySwitchState : IState, IResetable
{
	private HumanoidUpperBodyLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	private AnimancerState switchState;

	public HumanoidUpperBodySwitchState Init(HumanoidUpperBodyLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.25f)
	{
	}

	public void OnUpdate(float deltaTime)
	{
		if (!CheckStateTransition() && Parameter.bIsSwitchState)
		{
			switchState = Parameter.UpperBodyLayer.Play(Parameter.HumanAnimData.GetWeaponAnim().Switch, Parameter.AnimationData.IdleStateFadeTime.Idle_Aim_InTime);
			switchState.Speed = -1f;
		}
	}

	public void OnExit()
	{
	}

	public bool CheckStateTransition()
	{
		if (!Parameter.bIsSwitchState)
		{
			Fsm.TransitionState(EHumanoidUpperBodyLayerState.None);
			return true;
		}
		return false;
	}

	public void Reset()
	{
		switchState = null;
	}
}
