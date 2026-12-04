using Entitas;

namespace CSnap.Client;

public class HumanoidUpperBodyNoneState : IState, IResetable
{
	private HumanoidUpperBodyLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	public HumanoidUpperBodyNoneState Init(HumanoidUpperBodyLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.25f)
	{
		if (!CheckTransition())
		{
			Parameter.UpperBodyLayer.StartFade(0f, fadeinTime);
			Parameter.UpperBodyLayerAdditive_01?.StartFade(0f, fadeinTime);
			Parameter.UpperBodyLayerAdditive_02?.StartFade(0f, fadeinTime);
			Parameter.UpperBodyLayerAdditive_03?.StartFade(0f, fadeinTime);
			Parameter.UpperBodyMontageLayer_01?.StartFade(0f, fadeinTime);
			Parameter.UpperBodyMontageLayer_02?.StartFade(0f, fadeinTime);
			Parameter.UpperBodyMontageLayer_03?.StartFade(0f, fadeinTime);
		}
	}

	public void OnUpdate(float deltaTime)
	{
		CheckTransition();
	}

	public void OnLateUpdate(float deltaTime)
	{
	}

	public bool CheckTransition()
	{
		if (Parameter.bIsDead)
		{
			return true;
		}
		if (Parameter.bIsReloadState)
		{
			Fsm.TransitionState(EHumanoidUpperBodyLayerState.Reload);
			return true;
		}
		if (Parameter.bIsRaisingGun)
		{
			Fsm.TransitionState(EHumanoidUpperBodyLayerState.ZoomAndFire);
			return true;
		}
		if (Parameter.bIsSwitchState)
		{
			Fsm.TransitionState(EHumanoidUpperBodyLayerState.Switch);
			return true;
		}
		return false;
	}

	public void OnFixedUpdate(float deltaTime)
	{
	}

	public void OnExit()
	{
	}

	public void Reset()
	{
	}
}
