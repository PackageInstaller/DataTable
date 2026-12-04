using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class LevelPlayCameraCtrl : QuarterViewCameraController
{
	private uint _moveTimerId;

	public LevelPlayRegionController regionCtrl => parent as LevelPlayRegionController;

	public override Action<Func<UniTask>> AddPreloadAfterScene => regionCtrl.sceneCtrl.AddPreloadAfterScene;

	public override PlayerSightFocus.Priority sightPriority => PlayerSightFocus.Priority.MainScene;

	public LevelPlayCameraCtrl()
	{
		MsgDispatcher.AddListener<int>(MsgEventType.Level_NotifyStartCameraMotion, RecvStartCameraMotion);
		MsgDispatcher.AddListener<int, int>(MsgEventType.Level_CameraShake, RecvCameraShake);
	}

	protected override void OnSceneLoaded()
	{
		base.OnSceneLoaded();
		regionCtrl.playerCharacterCtrl.AddTouchGestureEvent(CameraGesture);
		regionCtrl.playerCharacterCtrl.AddTouchUpEvent(CameraTouchUp);
		regionCtrl.playerCharacterCtrl.AddTouchTapEvent(CameraTouchTap);
	}

	protected override Transform GetPlayerEntityTransform()
	{
		return regionCtrl.entityCtrl.GetMainCharacter()?.transform;
	}

	protected override int GetSceneDefaultCameraCid()
	{
		return regionCtrl.cfgRegionPack.cfgScene.DefaultCamera;
	}

	private async UniTask PlayScreenSwitchInternal(CfgLevelScreenSwitch screenSwitchCfg)
	{
		Vector3 targetPos = default;
		bool isForward = true;
		int targetEntity = screenSwitchCfg.TargetEntity;
		if (targetEntity > 0)
		{
			LevelPlayBaseEntity levelPlayBaseEntity = null;
			bool flag = LevelDataUtil.IsEntityTag(targetEntity);
			foreach (KeyValuePair<int, LevelPlayBaseEntity> entity in regionCtrl.entityCtrl.entitys)
			{
				if ((flag && entity.Value.ContainTag((ushort)targetEntity)) || (!flag && entity.Value.GetDynLevelEntity().mcid == targetEntity))
				{
					levelPlayBaseEntity = entity.Value;
					break;
				}
			}
			if (levelPlayBaseEntity == null)
			{
				LogGame.LogError($"根据tagId：{targetEntity} 找不到实体，请确保该实体在AOI范围内。");
				return;
			}
			targetPos = levelPlayBaseEntity.GetUnityVec3Pos();
		}
		else if (screenSwitchCfg.TargetPosition.Count == 3)
		{
			targetPos = screenSwitchCfg.TargetPosition.ToVector3(100f);
		}
		else if (targetEntity < 0)
		{
			isForward = false;
		}
		regionCtrl.playerCharacterCtrl.Standby(StandbyStateLockReason.CameraMove);
		CameraStateType oldCameraState = cameraState;
		cameraState = CameraStateType.ScreenSwitch;
		if (screenSwitchCfg.PreDelay > 0)
		{
			_moveTimerId = Singleton<TimerManager>.Instance.StartOneTimer(screenSwitchCfg.PreDelay.MillisecToSec());
			try
			{
				await _moveTimerId.AwaitTimer();
				_moveTimerId = 0u;
			}
			catch (OperationCanceledException)
			{
				EndScreenSwitch(oldCameraState);
				return;
			}
		}
		if (!_isActive)
		{
			return;
		}
		if (isForward)
		{
			targetMain.position = targetPos;
		}
		switch (screenSwitchCfg.SwitchType)
		{
		default:
			return;
		case LevelCameraSwitchType.SmoothMove:
		{
			float oldTime = cinemachineBrain.m_DefaultBlend.m_Time;
			cinemachineBrain.m_DefaultBlend.m_Time = screenSwitchCfg.MoveTime.MillisecToSec();
			vc_MoveTarget.gameObject.SetActive(isForward);
			_moveTimerId = Singleton<TimerManager>.Instance.StartOneTimer(screenSwitchCfg.MoveTime.MillisecToSec());
			try
			{
				await _moveTimerId.AwaitTimer();
				_moveTimerId = 0u;
				if (cinemachineBrain != null)
				{
					cinemachineBrain.m_DefaultBlend.m_Time = oldTime;
				}
			}
			catch (OperationCanceledException)
			{
				if (cinemachineBrain != null)
				{
					cinemachineBrain.m_DefaultBlend.m_Time = oldTime;
				}
				EndScreenSwitch(oldCameraState);
				return;
			}
			break;
		}
		case LevelCameraSwitchType.DirectCut:
			vc_MoveTarget.gameObject.SetActive(isForward);
			cinemachineBrain.ExInstantManualUpdate();
			break;
		}
		if (!_isActive)
		{
			return;
		}
		if (screenSwitchCfg.JumpId > 0)
		{
			CfgLevelScreenSwitch screenSwitchCfg2 = TableCenter.levelScreenSwitch.Get(screenSwitchCfg.JumpId);
			await PlayScreenSwitchInternal(screenSwitchCfg2);
			if (!_isActive)
			{
				return;
			}
		}
		EndScreenSwitch(oldCameraState);
	}

	private void EndScreenSwitch(CameraStateType prevState)
	{
		cameraState = prevState;
		regionCtrl?.playerCharacterCtrl?.QuitStandby(StandbyStateLockReason.CameraMove);
	}

	public async UniTask StartPlayCameraScreenSwitch(CfgLevelScreenSwitch screenSwitch)
	{
		targetMain.position = vc_Character.LookAt.transform.position;
		vc_MoveTarget.gameObject.SetActive(value: true);
		CancelScreenSwitch();
		await PlayScreenSwitchInternal(screenSwitch);
	}

	public void RecvStartCameraMotion(int levelScreenSwitchCid)
	{
		CfgLevelScreenSwitch cfgLevelScreenSwitch = TableCenter.levelScreenSwitch.Get(levelScreenSwitchCid);
		if (cfgLevelScreenSwitch == null)
		{
			LogGame.LogError(string.Format("[{0}|RecvStartCameraMotion]level screen switch cid is null:{1}", "levelScreenSwitchCid", levelScreenSwitchCid));
		}
		else
		{
			StartPlayCameraScreenSwitch(cfgLevelScreenSwitch).Forget();
		}
	}

	protected override IHouseWall CreateHouseWall(GameObject wallGo)
	{
		LevelHouseWall levelHouseWall = ClassPool<LevelHouseWall>.Get();
		levelHouseWall.Cache(wallGo);
		return levelHouseWall;
	}

	public void StartShake(int configIndex, float duration)
	{
		CameraShakeAsset cameraShakeAsset = regionCtrl.levelPlayCtrl.permanentResource.cameraShakeAsset;
		if (configIndex >= cameraShakeAsset.configs.Count)
		{
			LogGame.LogError($"启动相机震动失败，指定的index {configIndex} 大于配置总长度");
			return;
		}
		CameraShakeAsset.ShakeConfig config = cameraShakeAsset.configs.get_Item(configIndex);
		StartShake(config, duration);
	}

	private void RecvCameraShake(int index, int duration)
	{
		StartShake(index, duration.MillisecToSec());
	}

	private void CancelScreenSwitch()
	{
		if (_moveTimerId != 0)
		{
			_moveTimerId.StopTimer();
			_moveTimerId = 0u;
		}
	}

	protected override void OnDispose()
	{
		base.OnDispose();
		MsgDispatcher.RemoveListener<int>(MsgEventType.Level_NotifyStartCameraMotion, RecvStartCameraMotion);
		MsgDispatcher.RemoveListener<int, int>(MsgEventType.Level_CameraShake, RecvCameraShake);
		CancelScreenSwitch();
	}
}
