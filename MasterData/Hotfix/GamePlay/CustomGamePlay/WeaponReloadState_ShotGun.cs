#define LOG_PUBLISH
using CSnap.Core;
using Entitas;
using cfg.GamePlay;
using cfg.common;

namespace CustomGamePlay;

internal class WeaponReloadState_ShotGun : WeaponReloadState_Base
{
	private WeaponShotGunStateComponent _shotGunStateComponent;

	private bool _ignoreInputInterrupt;

	protected string _stopAudioEvent;

	protected EShotGunReloadState ShotGunReloadState
	{
		get
		{
			return (attachedEntity?.GetComponent<WeaponShotGunStateComponent, Game>())?.ShotGunReloadState ?? EShotGunReloadState.None;
		}
		set
		{
			attachedEntity.GetComponent<WeaponShotGunStateComponent, Game>().ShotGunReloadState = value;
		}
	}

	protected bool DelayEndReloadMark
	{
		get
		{
			return (attachedEntity?.GetComponent<WeaponShotGunStateComponent, Game>())?.DelayEndReloadMark ?? false;
		}
		set
		{
			attachedEntity.GetComponent<WeaponShotGunStateComponent, Game>().DelayEndReloadMark = value;
		}
	}

	protected bool InstantEndReloadMark
	{
		get
		{
			return (attachedEntity?.GetComponent<WeaponShotGunStateComponent, Game>())?.InstantEndReloadMark ?? false;
		}
		set
		{
			attachedEntity.GetComponent<WeaponShotGunStateComponent, Game>().InstantEndReloadMark = value;
		}
	}

	protected override void AddCameraEffectOnEnter()
	{
	}

	protected void AddCameraEffectOnStateEnter()
	{
		if (IsCameraOwnerEntity() && attachedWorld.IsRunningClient() && currentFireLogicComp is WeaponFireLogicInstantComponent)
		{
			string reloadCameraEffect = GetReloadCameraEffect();
			if (!string.IsNullOrEmpty(reloadCameraEffect))
			{
				CameraUtil.AddCameraEffect(OwnerRoleEntity, reloadCameraEffect);
			}
		}
	}

	protected void RemoveCameraEffectOnStateExit()
	{
		if (IsCameraOwnerEntity() && attachedWorld.IsRunningClient() && currentFireLogicComp is WeaponFireLogicInstantComponent)
		{
			string reloadCameraEffect = GetReloadCameraEffect();
			if (!string.IsNullOrEmpty(reloadCameraEffect))
			{
				CameraUtil.RemoveCameraEffect(OwnerRoleEntity, CameraEffectLayer.SingleFire, reloadCameraEffect);
			}
		}
	}

	protected override string GetReloadCameraEffect()
	{
		string result = null;
		if (currentFireLogicComp is WeaponFireLogicInstantComponent)
		{
			WeaponFireLogicInstantConfigData weaponFireLogicValue = GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>();
			switch (ShotGunReloadState)
			{
			case EShotGunReloadState.Reload_ThrowingShellWindow:
				result = weaponFireLogicValue.SGReloadThrowingShellWindowCameraEffect;
				break;
			case EShotGunReloadState.TiltGunBody_And_Reload:
				result = weaponFireLogicValue.SGTiltGunBodyAndReloadCameraEffect;
				break;
			case EShotGunReloadState.TiltGunBody:
				result = weaponFireLogicValue.SGTiltGunBodyCameraEffect;
				break;
			case EShotGunReloadState.Reload_Magazine_Loop:
				result = weaponFireLogicValue.SGReloadMagazineOneLoopCameraEffect;
				break;
			case EShotGunReloadState.Return_Normal:
				result = weaponFireLogicValue.EmptyReloadStateCameraEffect;
				break;
			}
		}
		return result;
	}

	public WeaponReloadState_ShotGun(CombatActorWeapon combatWeapon, World w)
		: base(combatWeapon, w)
	{
	}

	public override void OnEnter()
	{
		base.OnEnter();
	}

	public override void OnExit()
	{
		if (!string.IsNullOrEmpty(_stopAudioEvent))
		{
			AudioUtil.PostWeaponNormalEvent(attachedWorld, OwnerRoleEntity.ID, _stopAudioEvent);
			_stopAudioEvent = "";
		}
		RemoveCameraEffectOnStateExit();
		base.OnExit();
		Reset();
	}

	protected override float GetReloadStateTotalTime()
	{
		float num = 0f;
		FireMode fireMode = FireMode.First;
		BaseFireLogicConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue(attachedWorld, attachedEntity, fireMode);
		ClipDataComponent weaponClipComponent = WeaponFireUtil.GetWeaponClipComponent(attachedWorld, attachedEntity);
		ushort finalMaxClipAmmo = WeaponUtil.GetFinalMaxClipAmmo(attachedWorld, attachedEntity, OwnerRoleEntity, weaponFireLogicValue.ClipAmmoCount);
		ushort ammoCount = weaponClipComponent.GetAmmoCount(fireMode);
		int num2 = finalMaxClipAmmo - ammoCount;
		bool canTacticalReload = WeaponUtil.GetCanTacticalReload(weaponFireLogicData.FireLogicData);
		if (!IsEmptyReload & canTacticalReload)
		{
			num2++;
		}
		if (num2 <= 0)
		{
			return num;
		}
		if (IsEmptyReload)
		{
			num += WeaponUtil.GetSgReloadThrowingShellWindowTotalTime(attachedWorld, weaponFireLogicData, OwnerRoleEntity);
			num += WeaponUtil.GetSgTiltGunBodyTime(attachedWorld, weaponFireLogicData, OwnerRoleEntity);
			num2--;
		}
		else
		{
			num += WeaponUtil.GetSgTiltGunBodyAndReloadTotalTime(attachedWorld, weaponFireLogicData, OwnerRoleEntity);
			num2--;
		}
		if (num2 <= 0)
		{
			return num;
		}
		num += (float)num2 * WeaponUtil.GetSgReloadMagazineOneLoopTotalTime(attachedWorld, weaponFireLogicData, OwnerRoleEntity);
		return num + WeaponUtil.GetSgReturnNormalTime(attachedWorld, weaponFireLogicData, OwnerRoleEntity);
	}

	protected override void OnEnterAfterEquipped()
	{
		InitCommonValue();
		Reset();
		if (IsEmptyReload)
		{
			TransitionToState(EShotGunReloadState.Reload_ThrowingShellWindow);
		}
		else
		{
			TransitionToState(EShotGunReloadState.TiltGunBody_And_Reload);
		}
		PlayReloadSound();
		RefreshButtonCd();
	}

	private void Reset()
	{
		if (WeaponFireStateLocalComp != null)
		{
			WeaponFireStateLocalComp.hasReloadedAmmo = false;
		}
		ShotGunReloadState = EShotGunReloadState.None;
		DelayEndReloadMark = false;
		InstantEndReloadMark = false;
		_ignoreInputInterrupt = false;
	}

	public override void OnLogic(float dt)
	{
		if (_shotGunStateComponent == null)
		{
			Log.Error($"weaponID={WeaponId} 是霰弹枪却没有霰弹枪的状态机,请策划检查配置!!! _shotGunTempStateComponent is null");
			WeaponGotoStateType(EWeaponMainStateType.WS_Active);
			return;
		}
		if (!_ignoreInputInterrupt && attachedCombatActorWeapon.IsFiringInput && !DelayEndReloadMark)
		{
			DelayEndReloadMark = true;
		}
		if (_ignoreInputInterrupt && GetStateElapseTime() >= _shotGunStateComponent.NextInputEnableTime)
		{
			_ignoreInputInterrupt = false;
		}
		switch (ShotGunReloadState)
		{
		case EShotGunReloadState.None:
			Log.Error($"weaponID={WeaponId} 霰弹枪换弹进入了EShotGunReloadState.None状态");
			WeaponGotoStateType(EWeaponMainStateType.WS_Active);
			break;
		case EShotGunReloadState.Reload_ThrowingShellWindow:
			if (IsAutonomousEntity())
			{
				SetReloadCurPercent(GetStateElapseTime());
				if (GetStateElapseTime() >= _shotGunStateComponent.NextReloadTime)
				{
					AddAmmo(attachedWorld);
					_shotGunStateComponent.NextReloadTime = float.PositiveInfinity;
				}
			}
			if (GetStateElapseTime() >= _shotGunStateComponent.NextTargetTime)
			{
				if (DelayEndReloadMark)
				{
					DelayEndReloadMark = false;
					WeaponFireStateLocalComp.hasReloadedAmmo = true;
					WeaponGotoStateType(EWeaponMainStateType.WS_Active);
				}
				else if (IsFullAmmo(attachedWorld, attachedEntity, OwnerRoleEntity, currentFireLogicComp, weaponFireLogicData.FireLogicData, IsEmptyReload))
				{
					WeaponFireStateLocalComp.hasReloadedAmmo = true;
					WeaponGotoStateType(EWeaponMainStateType.WS_Active);
				}
				else
				{
					TransitionToState(EShotGunReloadState.TiltGunBody);
				}
			}
			break;
		case EShotGunReloadState.TiltGunBody_And_Reload:
			if (IsAutonomousEntity())
			{
				SetReloadCurPercent(GetStateElapseTime());
				if (GetStateElapseTime() >= _shotGunStateComponent.NextReloadTime)
				{
					AddAmmo(attachedWorld);
					_shotGunStateComponent.NextReloadTime = float.PositiveInfinity;
				}
			}
			if (GetStateElapseTime() >= _shotGunStateComponent.NextTargetTime)
			{
				if (DelayEndReloadMark)
				{
					DelayEndReloadMark = false;
					TransitionToState(EShotGunReloadState.Return_Normal);
				}
				else if (IsFullAmmo(attachedWorld, attachedEntity, OwnerRoleEntity, currentFireLogicComp, weaponFireLogicData.FireLogicData, IsEmptyReload))
				{
					TransitionToState(EShotGunReloadState.Return_Normal);
				}
				else
				{
					TransitionToState(EShotGunReloadState.Reload_Magazine_Loop);
				}
			}
			break;
		case EShotGunReloadState.TiltGunBody:
			if (GetStateElapseTime() >= _shotGunStateComponent.NextTargetTime)
			{
				if (DelayEndReloadMark)
				{
					DelayEndReloadMark = false;
					TransitionToState(EShotGunReloadState.Return_Normal);
				}
				else
				{
					TransitionToState(EShotGunReloadState.Reload_Magazine_Loop);
				}
			}
			break;
		case EShotGunReloadState.Reload_Magazine_Loop:
			if (IsAutonomousEntity())
			{
				if (DelayEndReloadMark)
				{
					DelayEndReloadMark = false;
					TransitionToState(EShotGunReloadState.Return_Normal);
					break;
				}
				SetReloadCurPercent(GetStateElapseTime());
				if (GetStateElapseTime() >= _shotGunStateComponent.NextReloadTime)
				{
					AddAmmo(attachedWorld);
					_shotGunStateComponent.NextReloadTime = float.PositiveInfinity;
				}
			}
			if (GetStateElapseTime() >= _shotGunStateComponent.NextTargetTime)
			{
				if (IsFullAmmo(attachedWorld, attachedEntity, OwnerRoleEntity, currentFireLogicComp, weaponFireLogicData.FireLogicData, IsEmptyReload))
				{
					TransitionToState(EShotGunReloadState.Return_Normal);
					break;
				}
				float stateElapseTime = GetStateElapseTime();
				float sgReloadMagazineOneLoopExecuteTime = WeaponUtil.GetSgReloadMagazineOneLoopExecuteTime(attachedWorld, weaponFireLogicData, OwnerRoleEntity);
				SetReloadPercent(stateElapseTime, stateElapseTime, stateElapseTime + sgReloadMagazineOneLoopExecuteTime);
				SetTargetTime(WeaponUtil.GetSgReloadMagazineOneLoopTotalTime(attachedWorld, weaponFireLogicData, OwnerRoleEntity));
				SetNextReloadTime(sgReloadMagazineOneLoopExecuteTime);
			}
			break;
		case EShotGunReloadState.Return_Normal:
			if (DelayEndReloadMark)
			{
				DelayEndReloadMark = false;
			}
			if (GetStateElapseTime() >= _shotGunStateComponent.NextTargetTime)
			{
				WeaponGotoStateType(EWeaponMainStateType.WS_Active);
			}
			break;
		}
		ElapseMainState(dt);
	}

	public void SetTargetTime(float timer)
	{
		_shotGunStateComponent.NextTargetTime = GetStateElapseTime() + timer;
	}

	public void SetNextReloadTime(float timer)
	{
		_shotGunStateComponent.NextReloadTime = GetStateElapseTime() + timer;
	}

	public void SetNextInputEnableTime(float timer)
	{
		_shotGunStateComponent.NextInputEnableTime = GetStateElapseTime() + timer;
	}

	public void InitCommonValue()
	{
		_shotGunStateComponent = attachedEntity.GetComponent<WeaponShotGunStateComponent, Game>();
	}

	private void TransitionToState(EShotGunReloadState targetState)
	{
		OnStateExit(ShotGunReloadState);
		ShotGunReloadState = targetState;
		OnStateEnter(ShotGunReloadState);
		OnReloadStateChange();
	}

	protected virtual void OnReloadStateChange()
	{
		SetLoopStateAudio();
	}

	private void OnStateEnter(EShotGunReloadState newState)
	{
		switch (newState)
		{
		case EShotGunReloadState.Reload_ThrowingShellWindow:
		{
			float stateElapseTime3 = GetStateElapseTime();
			float sgReloadThrowingShellWindowExecuteTime = WeaponUtil.GetSgReloadThrowingShellWindowExecuteTime(attachedWorld, weaponFireLogicData, OwnerRoleEntity);
			SetReloadPercent(stateElapseTime3, stateElapseTime3, stateElapseTime3 + sgReloadThrowingShellWindowExecuteTime);
			SetTargetTime(WeaponUtil.GetSgReloadThrowingShellWindowTotalTime(attachedWorld, weaponFireLogicData, OwnerRoleEntity));
			SetNextReloadTime(sgReloadThrowingShellWindowExecuteTime);
			_ignoreInputInterrupt = true;
			SetNextInputEnableTime(WeaponUtil.GetSgReloadThrowingShellWindowSkipFireTime(attachedWorld, weaponFireLogicData, OwnerRoleEntity));
			break;
		}
		case EShotGunReloadState.TiltGunBody_And_Reload:
		{
			float stateElapseTime2 = GetStateElapseTime();
			float sgTiltGunBodyAndReloadExecuteTime = WeaponUtil.GetSgTiltGunBodyAndReloadExecuteTime(attachedWorld, weaponFireLogicData, OwnerRoleEntity);
			SetReloadPercent(stateElapseTime2, stateElapseTime2, stateElapseTime2 + sgTiltGunBodyAndReloadExecuteTime);
			SetTargetTime(WeaponUtil.GetSgTiltGunBodyAndReloadTotalTime(attachedWorld, weaponFireLogicData, OwnerRoleEntity));
			SetNextReloadTime(WeaponUtil.GetSgTiltGunBodyAndReloadExecuteTime(attachedWorld, weaponFireLogicData, OwnerRoleEntity));
			break;
		}
		case EShotGunReloadState.TiltGunBody:
			SetTargetTime(WeaponUtil.GetSgTiltGunBodyTime(attachedWorld, weaponFireLogicData, OwnerRoleEntity));
			break;
		case EShotGunReloadState.Reload_Magazine_Loop:
		{
			float stateElapseTime = GetStateElapseTime();
			float sgReloadMagazineOneLoopExecuteTime = WeaponUtil.GetSgReloadMagazineOneLoopExecuteTime(attachedWorld, weaponFireLogicData, OwnerRoleEntity);
			SetReloadPercent(stateElapseTime, stateElapseTime, stateElapseTime + sgReloadMagazineOneLoopExecuteTime);
			SetTargetTime(WeaponUtil.GetSgReloadMagazineOneLoopTotalTime(attachedWorld, weaponFireLogicData, OwnerRoleEntity));
			SetNextReloadTime(sgReloadMagazineOneLoopExecuteTime);
			break;
		}
		case EShotGunReloadState.Return_Normal:
			WeaponFireStateLocalComp.hasReloadedAmmo = true;
			SetTargetTime(WeaponUtil.GetSgReturnNormalTime(attachedWorld, weaponFireLogicData, OwnerRoleEntity));
			break;
		}
		AddCameraEffectOnStateEnter();
	}

	private void OnStateExit(EShotGunReloadState oldState)
	{
	}

	public void SetLoopStateAudio()
	{
		if (attachedWorld == null || !attachedWorld.IsRunningClient() || !IsAutonomousEntity() || !(currentFireLogicComp is WeaponFireLogicInstantComponent))
		{
			return;
		}
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(attachedWorld, attachedEntity);
		if (weaponPersistenceConfigData.EnableSingleReloadSound)
		{
			switch (ShotGunReloadState)
			{
			case EShotGunReloadState.Reload_ThrowingShellWindow:
				PlayReloadLoopAudio(weaponPersistenceConfigData.Reload1SoundStart, weaponPersistenceConfigData.Reload1SoundStop);
				break;
			case EShotGunReloadState.TiltGunBody:
				PlayReloadLoopAudio(weaponPersistenceConfigData.Reload2SoundStart, weaponPersistenceConfigData.Reload2SoundStop);
				break;
			case EShotGunReloadState.TiltGunBody_And_Reload:
				PlayReloadLoopAudio(weaponPersistenceConfigData.Reload3SoundStart, weaponPersistenceConfigData.Reload3SoundStop);
				break;
			case EShotGunReloadState.Reload_Magazine_Loop:
				PlayReloadLoopAudio(weaponPersistenceConfigData.Reload4SoundStart, weaponPersistenceConfigData.Reload4SoundStop);
				break;
			case EShotGunReloadState.Return_Normal:
				PlayReloadLoopAudio(weaponPersistenceConfigData.Reload5SoundStart, weaponPersistenceConfigData.Reload5SoundStop);
				break;
			}
		}
	}

	protected void PlayReloadLoopAudio(string newAudioEvent, string newStopEvent)
	{
		if (!string.IsNullOrEmpty(_stopAudioEvent))
		{
			AudioUtil.PostWeaponNormalEvent(attachedWorld, OwnerRoleEntity.ID, _stopAudioEvent);
		}
		AudioUtil.PostWeaponNormalEvent(attachedWorld, OwnerRoleEntity.ID, newAudioEvent);
		_stopAudioEvent = newStopEvent;
	}

	private bool IsFullAmmo(World world, Entity wpEntity, Entity roleEntity, BaseFireLogicComponent fireLogic, BaseFireLogicConfigData fireLogicConfigData, bool bEmptyReload)
	{
		return AmmoReachMax();
	}

	protected override void AddAmmo(World world)
	{
		AddAmmoLogic(world);
	}

	protected override void AddAmmoLogic(World world)
	{
		bool realConsume = true;
		ChangeAndConsumeClipAmountDataByOneImpl(world, attachedEntity, currentFireLogicComp, realConsume);
	}

	private void ChangeAndConsumeClipAmountDataByOneImpl(World world, Entity wpEntity, BaseFireLogicComponent fireLogic, bool realConsume = true)
	{
		FireMode fireMode = fireLogic.m_FireMode;
		BaseFireLogicConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue(attachedWorld, wpEntity, fireMode);
		ClipDataComponent weaponClipComponent = WeaponFireUtil.GetWeaponClipComponent(world, wpEntity);
		ushort finalMaxClipAmmo = WeaponUtil.GetFinalMaxClipAmmo(world, wpEntity, OwnerRoleEntity, weaponFireLogicValue.ClipAmmoCount);
		ushort ammoCount = weaponClipComponent.GetAmmoCount(fireMode);
		int num = finalMaxClipAmmo - ammoCount;
		bool canTacticalReload = WeaponUtil.GetCanTacticalReload(weaponFireLogicData.FireLogicData);
		if (!IsEmptyReload & canTacticalReload)
		{
			num++;
		}
		bool flag = weaponClipComponent.GetCurrentCarriedAmmoCount(fireMode) > 0;
		if ((num > 0) & flag)
		{
			weaponClipComponent.SetAmmoCount(fireMode, (ushort)(ammoCount + 1));
			if (realConsume)
			{
				weaponClipComponent.SetCurrentCarriedAmmoCount(fireMode, (ushort)(weaponClipComponent.GetCurrentCarriedAmmoCount(fireMode) - 1));
			}
			WeaponFireUtil.SameFireLogicAmmoData(world, wpEntity, fireLogic);
			wpEntity.ModifyComponent<ClipDataComponent, Game>(1);
		}
	}
}
