using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.PlayerModule;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Lens.Gameplay.Modules.Story.NpcDialog;

public class NpcDialogMountProcess : NpcDialogProcess
{
	private bool _isFormationReady;

	private bool _isGround;

	private bool _needCheckGround;

	private float _startSwitchMainControlTime;

	private bool _isSwitchedMainControl;

	private bool _isDismountAniComplete;

	private float _startDismountTime;

	private IEventDispatcher<EMountEvent>.Listener _dismountAniEndListener;

	private bool _isMainControlSwitched;

	private bool _isMainHero;

	protected override void OnApply(NpcDialogController controller)
	{
		_isMainHero = EntityManager.ControllingEntity?.entity is HeroEntity;
		HeroEntity heroEntity = EntityManager.ControllingEntity?.GetEntity<HeroEntity>();
		if (heroEntity != null)
		{
			int id = heroEntity.data.heroConfig.id;
			_isMainHero = GameUtil.IsMainHero(id);
		}
		_needCheckGround = false;
		_isGround = true;
		_isFormationReady = true;
		_isSwitchedMainControl = false;
		_isDismountAniComplete = true;
		_startDismountTime = 0f;
		_isMainControlSwitched = false;
		if (AzurWorld.playerMgr.myPlayerData.isKiBoTransformMainControl)
		{
			_isMainControlSwitched = true;
			IsApplyComplete = true;
		}
		else if (controller.data.forceDismount && IsPlayerOnMount())
		{
			_isDismountAniComplete = false;
			_startDismountTime = Time.time;
			RegisterDismountAniEndListener();
			AzurWorld.mountMgr.ForceLeaveMount();
		}
		else
		{
			ApplyAfterDismountOrNoMountNeeded(controller);
		}
	}

	protected override void OnApplyUpdate(NpcDialogController controller, float deltaTime)
	{
		if (_needCheckGround)
		{
			if (EntityManager.ControllingEntity != null)
			{
				AliveEntity entity = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
				if ((entity != null && entity.data?.characterControlProperty?.characterMovement?.isGrounded == true) || (entity != null && entity.state?.IsSwimming() == true) || (entity != null && entity.state?.IsFlying() == true))
				{
					_isGround = true;
					_needCheckGround = false;
				}
			}
			if (_needCheckGround && Time.time - _startSwitchMainControlTime > 3f)
			{
				_isGround = true;
				_needCheckGround = false;
			}
		}
		if (_needCheckGround && Time.time - _startSwitchMainControlTime > 3f)
		{
			_isGround = true;
			_needCheckGround = false;
		}
		if (!_isFormationReady && Time.time - _startSwitchMainControlTime > 3f)
		{
			OnFormationReady();
		}
		if (!_isDismountAniComplete && Time.time - _startDismountTime > 5f)
		{
			_isDismountAniComplete = true;
			UnregisterDismountAniEndListener();
		}
		if (_isDismountAniComplete && !_isMainControlSwitched)
		{
			ApplyAfterDismountOrNoMountNeeded(controller);
		}
		if (_isFormationReady && _isGround && _isMainControlSwitched)
		{
			IsApplyComplete = true;
		}
	}

	private void OnFormationReady()
	{
		if (!_isFormationReady)
		{
			_isFormationReady = true;
			if (!_isMainHero)
			{
				PlaySwitchEffect();
			}
		}
	}

	private void ApplyAfterDismountOrNoMountNeeded(NpcDialogController controller)
	{
		if (_isMainControlSwitched)
		{
			return;
		}
		if (AzurWorld.playerMgr.myPlayerData.reviveStatus != EPlayerReviveStatus.None)
		{
			_isMainControlSwitched = true;
			IsApplyComplete = true;
			return;
		}
		StoryRuntimeHelper.SwitchMainControllerToIdle();
		if (controller.data.forceSwitchProtagonist)
		{
			RecordCurrentMainControlPosition(out var hasPos, out var pos, out var rot);
			AzurWorld.StoryMgr.OptionControlEntityState();
			AzurWorld.StoryMgr.CreatePlayerUnitAdapter();
			AzurWorld.playerMgr.myPlayerUnitAdapter.pause = true;
			_isFormationReady = false;
			_startSwitchMainControlTime = Time.time;
			if (hasPos)
			{
				AzurWorld.StoryMgr.unitAdapter.ResumePlayerUnit(OnFormationReady, isForce: true, isSyncLoad: true, pos, rot);
			}
			else
			{
				AzurWorld.StoryMgr.unitAdapter.ResumePlayerUnit(OnFormationReady, isForce: true, isSyncLoad: true);
			}
			_needCheckGround = true;
			_isGround = false;
			_isSwitchedMainControl = true;
			_isMainControlSwitched = true;
		}
		else
		{
			_needCheckGround = false;
			_isGround = true;
			_isFormationReady = true;
			_isMainControlSwitched = true;
			if (_isDismountAniComplete)
			{
				IsApplyComplete = true;
			}
		}
	}

	private bool IsPlayerOnMount()
	{
		PlayerManager playerMgr = AzurWorld.playerMgr;
		if (playerMgr == null)
		{
			return false;
		}
		return playerMgr.myPlayerData?.isMountMainControl == true;
	}

	private void RegisterDismountAniEndListener()
	{
		UnregisterDismountAniEndListener();
		_dismountAniEndListener = (EMountEvent evtId, VarList args) =>
		{
			_isDismountAniComplete = true;
			UnregisterDismountAniEndListener();
		};
		AzurWorld.mountMgr.RegisterEvent(EMountEvent.EMountLeaveAniEnd, _dismountAniEndListener);
	}

	private void UnregisterDismountAniEndListener()
	{
		if (_dismountAniEndListener != null)
		{
			AzurWorld.mountMgr?.UnregisterEvent(EMountEvent.EMountLeaveAniEnd, _dismountAniEndListener);
			_dismountAniEndListener = null;
		}
	}

	protected override void OnRevert(NpcDialogController controller)
	{
		UnregisterDismountAniEndListener();
		if (controller.stopReason == EStoryStopReason.Force)
		{
			IsRevertComplete = true;
			return;
		}
		if (!_isSwitchedMainControl || AzurWorld.playerMgr == null)
		{
			IsRevertComplete = true;
			return;
		}
		if (AzurWorld.playerMgr.myPlayerUnitAdapter != null && !AzurWorld.playerMgr.myPlayerData.isKiBoTransformMainControl)
		{
			RecordCurrentMainControlPosition();
			AzurWorld.StoryMgr.DisposePlayerUnitAdapter();
			AzurWorld.playerMgr.myPlayerUnitAdapter.pause = false;
			AzurWorld.playerMgr.myPlayerUnitAdapter.ResumePlayerUnit();
			if (!_isMainHero)
			{
				PlaySwitchEffect();
			}
		}
		IsRevertComplete = true;
	}

	private void PlaySwitchEffect()
	{
		HeroEntity heroEntity = EntityManager.ControllingEntity?.GetEntity<HeroEntity>();
		if (heroEntity != null)
		{
			MediaPackUtility.MediaPackRemoveImmediately(heroEntity.BindHandle, heroEntity.data.SwitchEffectId);
			int switchEffectId = MediaPackUtility.MediaPackPlay(BattleConfigManager.Data.switchEffectName, heroEntity.BindHandle, BattleConfigManager.Data.switchEffectRemainTime * 0.001f, EEffectBindType.Local, "Hips", default, EEffectBindTarget.Self, isUseWorldEffectScale: false, default, null, null, ignoreEntityFade: false, EEffectRotateType.Self, freezeRot: true);
			heroEntity.data.SetSwitchEffectId(switchEffectId);
			GraduallyFadeArgs graduallyFadeArgs = ClassManager.Get<GraduallyFadeArgs>();
			graduallyFadeArgs.duration = 0.4f;
			graduallyFadeArgs.resetProgress = true;
			graduallyFadeArgs.visible = true;
			heroEntity.Transmit(ETransmitType.GraduallyFade, graduallyFadeArgs);
			ClassManager.Free(graduallyFadeArgs);
			AudioManager.Play("Play_SFX_System_UI_SwitchCHAR");
		}
	}

	private static void RecordCurrentMainControlPosition()
	{
		RecordCurrentMainControlPosition(out var _, out var _, out var _);
	}

	private static void RecordCurrentMainControlPosition(out bool hasPos, out Vector3 pos, out Quaternion rot)
	{
		hasPos = false;
		pos = Vector3.zero;
		rot = Quaternion.identity;
		MyPlayerData myPlayerData = AzurWorld.playerMgr?.myPlayerData;
		if (myPlayerData != null && myPlayerData.TryGetControllingEntPosRot(out pos, out rot))
		{
			hasPos = true;
			myPlayerData.RecordPosAndRot(pos, rot);
			myPlayerData.mapData.PopulatePos(pos, rot.eulerAngles.y);
		}
	}
}
