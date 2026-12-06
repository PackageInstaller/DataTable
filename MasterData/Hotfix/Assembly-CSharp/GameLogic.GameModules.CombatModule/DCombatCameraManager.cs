using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatCameraManager : IDisposable, DCombatDefine.IFrameUpdator
{
	private class modeChangeCmd
	{
		public float ChangeDelay;

		public EnumCameraMode Mode;

		public float LagDeltaTo;

		public float LagSmooth;

		public float RotateXDeltaTo;

		public float PosYDeltaTo;

		public float FixSmooth;

		public modeChangeCmd(EnumCameraMode in_mode)
		{
			Mode = in_mode;
		}

		public EnumCameraMode Exec()
		{
			if (MonoSingleton<VGMain>.Get().BootMode != VGMain.Mode.Dev_ActorPreview)
			{
				Singleton<SignalManager>.Get().Find<Signal_World__CameraModeChange>()?.Invoke(LagDeltaTo, LagSmooth, RotateXDeltaTo, PosYDeltaTo, FixSmooth);
			}
			return Mode;
		}
	}

	private WorldCameraCradle.Updator _updator;

	private bool _cameraModeFightStatus;

	private EnumCameraMode _cameraMode;

	private modeChangeCmd _modeChangeCmd;

	private float _lastOperationTime;

	public bool CameraModeFightStatus => _cameraModeFightStatus;

	public EnumCameraMode CameraMode
	{
		get
		{
			return _cameraMode;
		}
		set
		{
			changeCameraMode(value);
		}
	}

	protected DCombatCameraManager()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__AttackBegin>(Callback_AttackBegin);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__AttackEnd>(Callback_AttackEnd);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__MoveBegin>(Callback_MoveBegin);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__HitBegin>(Callback_HitBegin);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__CombatStatusChange>(Callback_CameraModeStatusChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_StageTip_PlayMiddleShortEffect>(CallBack_PlayMiddleShortEffect);
		if (MonoSingleton<WorldCameraCradle>.Valid())
		{
			_updator = MonoSingleton<WorldCameraCradle>.Get().EnterOuterUpdate();
		}
	}

	public void Dispose()
	{
		if (MonoSingleton<WorldCameraCradle>.Valid())
		{
			MonoSingleton<WorldCameraCradle>.Get().ExitOuterUpdate();
		}
		_updator = null;
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__AttackBegin>(Callback_AttackBegin);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__AttackEnd>(Callback_AttackEnd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__MoveBegin>(Callback_MoveBegin);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__HitBegin>(Callback_HitBegin);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__CombatStatusChange>(Callback_CameraModeStatusChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_StageTip_PlayMiddleShortEffect>(CallBack_PlayMiddleShortEffect);
	}

	public int GetTimeScale()
	{
		return 1;
	}

	public void Update(DCombatDefine.FrameWatch time)
	{
		if (!MonoSingleton<WorldCameraCradle>.Valid())
		{
			return;
		}
		_updator?.Invoke(time.deltaTime);
		if (_modeChangeCmd != null)
		{
			_modeChangeCmd.ChangeDelay -= time.deltaTime;
			if (_modeChangeCmd.ChangeDelay <= 0f)
			{
				_cameraMode = _modeChangeCmd.Exec();
				_modeChangeCmd = null;
			}
		}
		if (!GLMisc.IsCombatInMovieSHow())
		{
			_lastOperationTime += time.deltaTime;
		}
		if (_cameraMode == (EnumCameraMode)((!_cameraModeFightStatus) ? 1 : 2))
		{
			float num = (_cameraModeFightStatus ? GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LEVELCAMERA_BATTLE_LeaveSwitchTime) : GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LEVELCAMERA_ACTIVE_LeaveSwitchTime));
			if (GLMisc.GetFrameTime() - _lastOperationTime > num)
			{
				CameraMode = EnumCameraMode.Idle;
			}
		}
	}

	public void Play()
	{
	}

	public void Stop()
	{
	}

	private void changeCameraMode(EnumCameraMode in_to)
	{
		EnumCameraMode cameraMode = _cameraMode;
		if (cameraMode == in_to)
		{
			_modeChangeCmd = null;
			return;
		}
		modeChangeCmd modeChangeCmd2 = new modeChangeCmd(in_to);
		switch (in_to)
		{
		case EnumCameraMode.Idle:
			modeChangeCmd2.LagDeltaTo = 0f;
			modeChangeCmd2.RotateXDeltaTo = 0f;
			modeChangeCmd2.PosYDeltaTo = 0f;
			break;
		case EnumCameraMode.Active:
			modeChangeCmd2.LagDeltaTo = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LEVELCAMERA_ACTIVE_DeltaLag);
			modeChangeCmd2.RotateXDeltaTo = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LEVELCAMERA_ACTIVE_DeltaXRotate);
			modeChangeCmd2.PosYDeltaTo = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LEVELCAMERA_ACTIVE_DeltaYOffset);
			break;
		case EnumCameraMode.Battle:
			modeChangeCmd2.LagDeltaTo = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LEVELCAMERA_BATTLE_DeltaLag);
			modeChangeCmd2.RotateXDeltaTo = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LEVELCAMERA_BATTLE_DeltaXRotate);
			modeChangeCmd2.PosYDeltaTo = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LEVELCAMERA_BATTLE_DeltaYOffset);
			break;
		case EnumCameraMode.SkillTarget:
			modeChangeCmd2.LagDeltaTo = 0f;
			modeChangeCmd2.RotateXDeltaTo = 0f;
			modeChangeCmd2.PosYDeltaTo = 0f;
			break;
		}
		modeChangeCmd2.LagSmooth = getLagSmooth(cameraMode, in_to);
		modeChangeCmd2.FixSmooth = getFixSmooth(cameraMode, in_to);
		modeChangeCmd2.ChangeDelay = getModeChangeDelay(cameraMode, in_to);
		if (modeChangeCmd2.ChangeDelay == 0f)
		{
			_cameraMode = modeChangeCmd2.Exec();
		}
		else
		{
			_modeChangeCmd = modeChangeCmd2;
		}
	}

	private float getModeChangeDelay(EnumCameraMode in_fromMode, EnumCameraMode in_toMode)
	{
		if (_modeChangeCmd != null)
		{
			return _modeChangeCmd.ChangeDelay;
		}
		if (in_fromMode == EnumCameraMode.Battle && in_toMode == EnumCameraMode.Active)
		{
			return GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LEVELCAMERA_BATTLE_OutSwitchTime);
		}
		if (in_fromMode == EnumCameraMode.SkillTarget)
		{
			return GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LEVELCAMERA_SKILL_SwitchTime);
		}
		return 0f;
	}

	private float getLagSmooth(EnumCameraMode in_fromMode, EnumCameraMode in_toMode)
	{
		if (in_fromMode == EnumCameraMode.Idle && in_toMode == EnumCameraMode.Active)
		{
			return GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LEVELCAMERA_ACTIVE_DeltaLagInSmooth);
		}
		if (in_fromMode == EnumCameraMode.Active && in_toMode == EnumCameraMode.Idle)
		{
			return GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LEVELCAMERA_ACTIVE_DeltaLagLeaveSmooth);
		}
		if ((in_fromMode == EnumCameraMode.Idle || in_fromMode == EnumCameraMode.Active) && in_toMode == EnumCameraMode.Battle)
		{
			return GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LEVELCAMERA_BATTLE_DeltaLagInSmooth);
		}
		if (in_fromMode == EnumCameraMode.Battle && in_toMode == EnumCameraMode.Active)
		{
			return GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LEVELCAMERA_BATTLE_DeltaLagOutSmooth);
		}
		if (in_fromMode == EnumCameraMode.Battle && in_toMode == EnumCameraMode.Idle)
		{
			return GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LEVELCAMERA_BATTLE_DeltaLagLeaveSmooth);
		}
		if (in_toMode == EnumCameraMode.SkillTarget)
		{
			return GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LEVELCAMERA_SKILL_OffsetSmooth);
		}
		if (in_fromMode == EnumCameraMode.SkillTarget)
		{
			_ = 2;
			return 0f;
		}
		return 0f;
	}

	private float getFixSmooth(EnumCameraMode in_fromMode, EnumCameraMode in_toMode)
	{
		if (in_fromMode == EnumCameraMode.Idle && in_toMode == EnumCameraMode.Active)
		{
			return GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LEVELCAMERA_ACTIVE_DeltaFIXInSmooth);
		}
		if (in_fromMode == EnumCameraMode.Active && in_toMode == EnumCameraMode.Idle)
		{
			return GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LEVELCAMERA_ACTIVE_DeltaFIXLeaveSmooth);
		}
		if ((in_fromMode == EnumCameraMode.Idle || in_fromMode == EnumCameraMode.Active) && in_toMode == EnumCameraMode.Battle)
		{
			return GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LEVELCAMERA_BATTLE_DeltaFIXInSmooth);
		}
		if (in_fromMode == EnumCameraMode.Battle && in_toMode == EnumCameraMode.Active)
		{
			return GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LEVELCAMERA_BATTLE_DeltaFIXOutSmooth);
		}
		if (in_fromMode == EnumCameraMode.Battle && in_toMode == EnumCameraMode.Idle)
		{
			return GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_LEVELCAMERA_BATTLE_DeltaFIXLeaveSmooth);
		}
		if (in_fromMode != EnumCameraMode.SkillTarget)
		{
			_ = 3;
		}
		return 0f;
	}

	private void Callback_CameraModeStatusChange(bool in_fightMode)
	{
		if (_cameraModeFightStatus != in_fightMode)
		{
			_cameraModeFightStatus = in_fightMode;
			CameraMode = ((!in_fightMode) ? EnumCameraMode.Active : EnumCameraMode.Battle);
		}
	}

	private void CallBack_PlayMiddleShortEffect(string effectName, float delay)
	{
		Callback_MoveBegin(null);
	}

	private void Callback_AttackBegin(DCombater combater, SkillAction sa, bool withTarget, ActionData ad)
	{
		_lastOperationTime = GLMisc.GetFrameTime();
		if (withTarget)
		{
			Singleton<SignalManager>.Get().Find<Signal_World__CameraCheckTarget>()?.Invoke(value: true);
		}
		if (combater != null && combater.SkillTarget != null && combater.SkillTarget.Alive && MonoSingleton<WorldCameraCradle>.Valid() && MonoSingleton<WorldCameraCradle>.Get().active != null && MonoSingleton<WorldCameraCradle>.Get().active.schema == WorldCameraRouter.RouterSchema._007 && _cameraModeFightStatus)
		{
			CameraMode = EnumCameraMode.SkillTarget;
		}
		else
		{
			Callback_MoveBegin(combater);
		}
	}

	private void Callback_AttackEnd(DCombater combater, SkillAction sa)
	{
		_lastOperationTime = GLMisc.GetFrameTime();
		if (MonoSingleton<WorldCameraCradle>.Valid() && MonoSingleton<WorldCameraCradle>.Get().active != null && MonoSingleton<WorldCameraCradle>.Get().active.schema == WorldCameraRouter.RouterSchema._007 && _cameraModeFightStatus && CameraMode == EnumCameraMode.SkillTarget)
		{
			CameraMode = EnumCameraMode.Battle;
		}
	}

	private void Callback_MoveBegin(DCombater combater)
	{
		_lastOperationTime = GLMisc.GetFrameTime();
		if (CameraMode == EnumCameraMode.Idle || CameraMode == (EnumCameraMode)((!_cameraModeFightStatus) ? 1 : 2))
		{
			CameraMode = ((!_cameraModeFightStatus) ? EnumCameraMode.Active : EnumCameraMode.Battle);
		}
	}

	private void Callback_HitBegin(DCombater combater, GameData_HitAction hit)
	{
		Callback_MoveBegin(combater);
	}
}
