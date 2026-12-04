using Animancer;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class HumanoidUpperBodyReloadState : IState, IResetable
{
	private HumanoidUpperBodyLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	private AnimancerState reloadState;

	private MotionTransition _currentReloadAnim;

	public HumanoidUpperBodyReloadState Init(HumanoidUpperBodyLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.25f)
	{
		_currentReloadAnim = null;
		Parameter.UpperLayerShouldPlayFullBody = true;
		UpdateAnimation(fadeinTime);
	}

	public void OnUpdate(float deltaTime)
	{
		if (!CheckStateTransition() && Parameter.HumanAnimData.GetWeaponAnim().SingleReloadMode)
		{
			UpdateAnimation();
		}
	}

	private void UpdateAnimation(float fadeinTime = 0.25f)
	{
		if (Parameter.bIsReloadState)
		{
			MotionTransition currentReloadAnim = AnimCommonUtil.GetCurrentReloadAnim(Parameter);
			if (currentReloadAnim != null && !(currentReloadAnim.Clip == null) && currentReloadAnim != _currentReloadAnim)
			{
				_currentReloadAnim = currentReloadAnim;
				float fadeDurationTime = GetFadeDurationTime(Parameter, _currentReloadAnim);
				reloadState = Parameter.UpperBodyLayer.Play(_currentReloadAnim, fadeDurationTime, FadeMode.FromStart);
				reloadState.Speed = Parameter.ReloadSpeed;
			}
		}
	}

	private float GetFadeDurationTime(HumanoidFsmParameter parameter, MotionTransition reloadAnim)
	{
		if ((parameter.bIsSniperGunReload && parameter.SniperReloadState != ESniperReloadState.None) || (parameter.bIsShotGunReload && parameter.ShotGunReloadState != EShotGunReloadState.None))
		{
			return 0f;
		}
		return reloadAnim.FadeDuration;
	}

	public void OnExit()
	{
		_currentReloadAnim = null;
		Parameter.UpperLayerShouldPlayFullBody = false;
	}

	public bool CheckStateTransition()
	{
		if (Parameter.bIsDead)
		{
			Fsm.TransitionState(EHumanoidUpperBodyLayerState.None);
			return true;
		}
		if (!Parameter.bIsReloadState)
		{
			ExitCurrentState();
			return true;
		}
		return false;
	}

	private void ExitCurrentState()
	{
		if (Parameter.bIsRaisingGun)
		{
			Fsm.TransitionState(EHumanoidUpperBodyLayerState.ZoomAndFire);
		}
		else
		{
			Fsm.TransitionState(EHumanoidUpperBodyLayerState.None);
		}
	}

	public void Reset()
	{
		reloadState = null;
		_currentReloadAnim = null;
	}
}
