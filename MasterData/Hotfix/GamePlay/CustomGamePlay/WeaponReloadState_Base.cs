using System;
using CSnap.Core;
using CSnap.HFSM;
using CustomGamePlay.MessageService;
using Entitas;
using cfg.GamePlay;

namespace CustomGamePlay;

internal class WeaponReloadState_Base : WeaponFSMState_Base
{
	protected WeaponFireStateLocalComponent WeaponFireStateLocalComp;

	protected WeaponReloadPercentComponent WeaponReloadPercentComp;

	private Action _OnVirtualAbilityInterruptAction;

	private bool reloadCompelete;

	private AudioUtil.LoopAudioInfo _loopAudioInfo;

	protected bool IsEmptyReload
	{
		get
		{
			return (attachedEntity?.GetComponent<WeaponFireStateLocalComponent, Game>())?.IsEmptyReload ?? false;
		}
		set
		{
			attachedEntity.GetComponent<WeaponFireStateLocalComponent, Game>().IsEmptyReload = value;
		}
	}

	protected virtual void AddCameraEffectOnEnter()
	{
		if (IsCameraOwnerEntity() && attachedWorld.IsRunningClient())
		{
			string reloadCameraEffect = GetReloadCameraEffect();
			if (!string.IsNullOrEmpty(reloadCameraEffect))
			{
				CameraUtil.AddCameraEffect(OwnerRoleEntity, reloadCameraEffect);
			}
		}
	}

	protected virtual string GetReloadCameraEffect()
	{
		string result = null;
		if (currentFireLogicComp is WeaponFireLogicInstantComponent)
		{
			WeaponFireLogicInstantConfigData weaponFireLogicValue = GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>();
			result = ((!IsEmptyReload) ? weaponFireLogicValue.ReloadStateCameraEffect : weaponFireLogicValue.EmptyReloadStateCameraEffect);
		}
		return result;
	}

	protected override void SetFSMTransition()
	{
		base.SetFSMTransition();
		weaponFsmComp.FSMInstance.GetLayerFsm(EWeaponLayer.BaseLayer).AddTransition(new Transition<byte>(7, 5, (Transition<byte> t) => (!WeaponFireTypeUtil.IsChargingWeapon(attachedWorld, attachedEntity) && IsWillGoToFire()) ? true : false));
		weaponFsmComp.FSMInstance.GetLayerFsm(EWeaponLayer.BaseLayer).AddTransition(new Transition<byte>(7, 4, (Transition<byte> t) => IsWillGoToCharging() ? true : false));
		weaponFsmComp.FSMInstance.GetLayerFsm(EWeaponLayer.BaseLayer).AddTransition(new Transition<byte>(7, 2, (Transition<byte> t) =>
		{
			if (!IsWillGoToFire() && !IsWillGoToCharging() && reloadCompelete)
			{
				IsWillGoToFire();
				return true;
			}
			return false;
		}));
	}

	protected bool IsWillGoToCharging()
	{
		if (WeaponFireTypeUtil.IsChargingWeapon(attachedWorld, attachedEntity) && !WeaponFireTypeUtil.IsIgnoreCharging(attachedWorld, attachedEntity))
		{
			if (attachedCombatActorWeapon.IsStartFireInput || attachedCombatActorWeapon.IsFiringInput)
			{
				return CurrentStateCanFire();
			}
			return false;
		}
		return false;
	}

	protected bool IsWillGoToFire()
	{
		if (attachedCombatActorWeapon.IsStartFireInput || attachedCombatActorWeapon.IsFiringInput)
		{
			return CurrentStateCanFire();
		}
		return false;
	}

	public WeaponReloadState_Base(CombatActorWeapon combatWeapon, World w)
		: base(combatWeapon, w)
	{
		_OnVirtualAbilityInterruptAction = OnVirtualAbilityInterrupt;
	}

	private void UpdateIsEmptyReload()
	{
		ClipDataComponent weaponClipComponent = WeaponFireUtil.GetWeaponClipComponent(attachedWorld, attachedEntity);
		FireMode fireMode = currentFireLogicComp.m_FireMode;
		IsEmptyReload = weaponClipComponent.GetAmmoCount(fireMode) == 0;
	}

	public override void OnEnter()
	{
		reloadCompelete = false;
		WeaponFireStateLocalComp = attachedEntity.GetComponent<WeaponFireStateLocalComponent, Game>();
		WeaponReloadPercentComp = attachedEntity.GetComponent<WeaponReloadPercentComponent, Game>();
		base.OnEnter();
		UpdateIsEmptyReload();
		WeaponParamLocalComponent component = attachedEntity.GetComponent<WeaponParamLocalComponent, Game>();
		CheckEquipWeaponMesh();
		OnEnterAfterEquipped();
		component.ResetInConnected();
		WeaponFireUtil.SetFireCountPersistValue(attachedEntity, 0);
		if (attachedWorld.IsRunningClient())
		{
			attachedCombatActorWeapon.WeaponActor.PlayReloadEffect();
		}
		if (attachedWorld.IsRunningDedicatedServer() || attachedWorld.IsStandalone)
		{
			MoveStateEnterCommandArgs oneObject = CommonObjectPool.Instance().GetOneObject<MoveStateEnterCommandArgs>();
			oneObject.Init(3);
			PassiveSkillUtils.DoCommand(attachedWorld, OwnerRoleEntity.ID, OwnerRoleEntity.ID, CommandID.EOnMoveStateEnter, oneObject);
		}
		WeaponResetUtil.ResetWeaponIsAimingByWeapon(attachedEntity);
		WeaponParamLocalComponent weaponParamLocalComponent = attachedEntity?.GetComponent<WeaponParamLocalComponent, Game>();
		if (weaponParamLocalComponent != null)
		{
			weaponParamLocalComponent.CachedScopeState = false;
		}
		AddCameraEffectOnEnter();
		if (attachedWorld.IsRunningClient() && attachedEntity.IsAutonomousEntity(attachedWorld))
		{
			if (AbilityUtils.GetAbilitySlotAbility(attachedWorld, OwnerRoleEntity.ID, EAbilitySlotType.Reload) is VirtualAbilityBase virtualAbilityBase)
			{
				virtualAbilityBase.RegisterOnVirtualAbilityInterrupt(_OnVirtualAbilityInterruptAction);
			}
			AbilityUtils.TryTriggerAbilitySlot(attachedWorld, OwnerRoleEntity.ID, EAbilitySlotType.Reload);
		}
	}

	public override void OnExit()
	{
		if (attachedWorld.IsRunningDedicatedServer() || attachedWorld.IsStandalone)
		{
			MoveStateExitCommandArgs oneObject = CommonObjectPool.Instance().GetOneObject<MoveStateExitCommandArgs>();
			oneObject.Init(3);
			PassiveSkillUtils.DoCommand(attachedWorld, OwnerRoleEntity.ID, OwnerRoleEntity.ID, CommandID.EOnMoveStateExit, oneObject);
		}
		StopReloadSound();
		RefreshButtonCd(isCancelCd: true);
		base.OnExit();
		if (!reloadCompelete && attachedWorld.IsRunningClient() && attachedEntity.IsAutonomousEntity(attachedWorld))
		{
			if (AbilityUtils.GetAbilitySlotAbility(attachedWorld, OwnerRoleEntity.ID, EAbilitySlotType.Reload) is VirtualAbilityBase virtualAbilityBase)
			{
				virtualAbilityBase.UnregisterOnVirtualAbilityInterrupt(_OnVirtualAbilityInterruptAction);
			}
			AbilityUtils.FinishVirtualAbilityBySlot_Client(attachedWorld, OwnerRoleEntity.ID, EAbilitySlotType.Reload);
		}
		if (attachedWorld.IsRunningClient() && attachedEntity.IsAutonomousEntity(attachedWorld))
		{
			SetReloadCurPercent(0f);
		}
	}

	protected virtual void OnEnterAfterEquipped()
	{
		WeaponFireUtil.GetWeaponClipComponent(attachedWorld, attachedEntity);
		_ = currentFireLogicComp.m_FireMode;
		WeaponFireStateLocalComp.hasReloadedAmmo = false;
		PlayReloadSound();
		RefreshButtonCd();
	}

	protected void RefreshButtonCd(bool isCancelCd = false)
	{
		if (IsAutonomousEntity() && (OwnerRoleEntity == null || !GamePlayStaticUtils.IsInStatusEffect(attachedWorld, OwnerRoleEntity.ID, EStatusEffectType.Stun)) && (OwnerRoleEntity == null || !GamePlayStaticUtils.IsInStatusEffect(attachedWorld, OwnerRoleEntity.ID, EStatusEffectType.Freeze)))
		{
			float reloadStateTotalTime = GetReloadStateTotalTime();
			float reloadExecuteTime = GetReloadExecuteTime();
			IMessageSystem service = attachedWorld.GetService<IMessageSystem>("MessageService");
			service.DoBroadCast(9011u, new FRefreshButtonCD
			{
				CdButtonType = ECdButtonType.ReloadButton,
				CurrentCDTime = (isCancelCd ? reloadStateTotalTime : 0f),
				MaxCDTime = reloadStateTotalTime
			});
			service.DoBroadCast(9011u, new FRefreshButtonCD
			{
				CdButtonType = ECdButtonType.ReloadExecuteButton,
				CurrentCDTime = (isCancelCd ? reloadExecuteTime : 0f),
				MaxCDTime = reloadExecuteTime
			});
		}
	}

	protected virtual float GetReloadStateTotalTime()
	{
		float baseValue = (IsEmptyReload ? weaponFireLogicData.FireLogicData.EmptyReloadStateTotalTime : weaponFireLogicData.FireLogicData.ReloadStateTotalTime);
		return WeaponUtil.GetFinalReloadTimeAffectedByReloadSpeed(attachedWorld, OwnerRoleEntity, baseValue);
	}

	protected float GetReloadExecuteTime()
	{
		return WeaponUtil.GetReloadExecuteTime(attachedWorld, weaponFireLogicData, OwnerRoleEntity, IsEmptyReload);
	}

	public override void OnLogic(float dt)
	{
		base.OnLogic(dt);
		float reloadStateTotalTime = GetReloadStateTotalTime();
		float reloadExecuteTime = GetReloadExecuteTime();
		if (IsAutonomousEntity())
		{
			ClipDataComponent weaponClipComponent = WeaponFireUtil.GetWeaponClipComponent(attachedWorld, attachedEntity);
			FireMode fireMode = currentFireLogicComp.m_FireMode;
			if (weaponClipComponent.GetCurrentCarriedAmmoCount(fireMode) <= 0 && !WeaponFireStateLocalComp.hasReloadedAmmo)
			{
				WeaponGotoStateType(EWeaponMainStateType.WS_Active);
				return;
			}
			ElapseMainState(dt);
			float stateElapseTime = GetStateElapseTime();
			SetReloadPercent(0f, stateElapseTime, reloadExecuteTime);
			if (stateElapseTime >= reloadExecuteTime && !WeaponFireStateLocalComp.hasReloadedAmmo)
			{
				AddAmmo(attachedWorld);
			}
			if (!(GetStateElapseTime() >= reloadStateTotalTime))
			{
				return;
			}
			reloadCompelete = true;
			if (attachedWorld.IsRunningClient() && attachedEntity.IsAutonomousEntity(attachedWorld))
			{
				if (AbilityUtils.GetAbilitySlotAbility(attachedWorld, OwnerRoleEntity.ID, EAbilitySlotType.Reload) is VirtualAbilityBase virtualAbilityBase)
				{
					virtualAbilityBase.UnregisterOnVirtualAbilityInterrupt(_OnVirtualAbilityInterruptAction);
				}
				AbilityUtils.FinishVirtualAbilityBySlot_Client(attachedWorld, OwnerRoleEntity.ID, EAbilitySlotType.Reload);
			}
		}
		else
		{
			if (OwnerRoleEntity == null || attachedEntity == null)
			{
				return;
			}
			ElapseMainState(dt);
			if (weaponFireLogicData != null && GetStateElapseTime() >= reloadStateTotalTime * 0.95f)
			{
				WeaponParamLocalComponent component = attachedEntity.GetComponent<WeaponParamLocalComponent, Game>();
				if (attachedWorld.IsRunningClient() && !component.changeClipFinshTP)
				{
					_ = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(attachedWorld, attachedEntity).DropClipAssetID1P;
					_ = 0;
					component.changeClipFinshTP = true;
				}
			}
		}
	}

	protected void SetReloadCurPercent(float cur)
	{
		if (WeaponReloadPercentComp != null)
		{
			WeaponReloadPercentComp.ReloadCurTime = cur;
		}
	}

	protected void SetReloadPercent(float start, float cur, float next)
	{
		if (WeaponReloadPercentComp != null)
		{
			WeaponReloadPercentComp.ReloadStartTime = start;
			WeaponReloadPercentComp.ReloadCurTime = cur;
			WeaponReloadPercentComp.ReloadNextTime = next;
		}
	}

	protected virtual void AddAmmo(World world)
	{
		if (!WeaponFireStateLocalComp.hasReloadedAmmo)
		{
			AddAmmoLogic(world);
			WeaponFireStateLocalComp.hasReloadedAmmo = true;
		}
	}

	protected virtual void AddAmmoLogic(World world)
	{
		bool realConsume = true;
		ChangeAndConsumeClipAmountDataImpl(world, attachedEntity, currentFireLogicComp, realConsume);
	}

	private void ChangeAndConsumeClipAmountDataImpl(World world, Entity wpEntity, BaseFireLogicComponent fireLogic, bool realConsume = true)
	{
		BaseFireLogicConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue(attachedWorld, wpEntity, fireLogic.m_FireMode);
		ClipDataComponent weaponClipComponent = WeaponFireUtil.GetWeaponClipComponent(world, wpEntity);
		FireMode fireMode = fireLogic.m_FireMode;
		ushort finalMaxClipAmmo = WeaponUtil.GetFinalMaxClipAmmo(world, wpEntity, OwnerRoleEntity, weaponFireLogicValue.ClipAmmoCount);
		ushort ammoCount = weaponClipComponent.GetAmmoCount(fireMode);
		int num = finalMaxClipAmmo - ammoCount;
		bool canTacticalReload = WeaponUtil.GetCanTacticalReload(weaponFireLogicData.FireLogicData);
		if (!IsEmptyReload & canTacticalReload)
		{
			num++;
		}
		if (weaponClipComponent.GetCurrentCarriedAmmoCount(fireMode) > num)
		{
			weaponClipComponent.SetAmmoCount(fireMode, (ushort)(ammoCount + num));
			if (realConsume)
			{
				weaponClipComponent.SetCurrentCarriedAmmoCount(fireMode, (ushort)(weaponClipComponent.GetCurrentCarriedAmmoCount(fireMode) - num));
			}
		}
		else
		{
			ushort num2 = (ushort)(ammoCount + weaponClipComponent.GetCurrentCarriedAmmoCount(fireMode));
			weaponClipComponent.SetAmmoCount(fireMode, num2);
			if (realConsume)
			{
				weaponClipComponent.SetCurrentCarriedAmmoCount(fireMode, 0);
			}
		}
		WeaponFireUtil.SameFireLogicAmmoData(world, wpEntity, fireLogic);
		wpEntity.ModifyComponent<ClipDataComponent, Game>(1);
	}

	protected virtual void StopReloadSound()
	{
		if (!attachedWorld.IsRunningClient() || attachedEntity == null || OwnerRoleEntity == null)
		{
			return;
		}
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(attachedWorld, attachedEntity);
		if (weaponPersistenceConfigData == null)
		{
			return;
		}
		if (_loopAudioInfo.Active)
		{
			string eventName;
			if (_loopAudioInfo.CameraOwner)
			{
				eventName = (_loopAudioInfo.IsEmptyReload ? weaponPersistenceConfigData.StopEmptyReloadSound1P : weaponPersistenceConfigData.StopReloadSound1P);
			}
			else
			{
				eventName = (_loopAudioInfo.IsEmptyReload ? weaponPersistenceConfigData.StopEmptyReloadSound3P : weaponPersistenceConfigData.StopReloadSound3P);
			}
			AudioUtil.PostWeaponNormalEvent(attachedWorld, OwnerRoleEntity.ID, eventName);
			_loopAudioInfo.Active = false;
		}
		else
		{
			string eventName2;
			if (CameraUtil.IsCameraOwnerEntity(attachedWorld, OwnerRoleEntity.ID))
			{
				eventName2 = (IsEmptyReload ? weaponPersistenceConfigData.StopEmptyReloadSound1P : weaponPersistenceConfigData.StopReloadSound1P);
			}
			else
			{
				eventName2 = (IsEmptyReload ? weaponPersistenceConfigData.StopEmptyReloadSound3P : weaponPersistenceConfigData.StopReloadSound3P);
			}
			AudioUtil.PostWeaponNormalEvent(attachedWorld, OwnerRoleEntity.ID, eventName2);
		}
	}

	protected virtual void PlayReloadSound()
	{
		if (!attachedWorld.IsRunningClient() || OwnerRoleEntity == null)
		{
			return;
		}
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(attachedWorld, attachedEntity);
		if (weaponPersistenceConfigData == null)
		{
			return;
		}
		if (_loopAudioInfo.Active)
		{
			string eventName;
			if (_loopAudioInfo.CameraOwner)
			{
				eventName = (_loopAudioInfo.IsEmptyReload ? weaponPersistenceConfigData.StopEmptyReloadSound1P : weaponPersistenceConfigData.StopReloadSound1P);
			}
			else
			{
				eventName = (_loopAudioInfo.IsEmptyReload ? weaponPersistenceConfigData.StopEmptyReloadSound3P : weaponPersistenceConfigData.StopReloadSound3P);
			}
			AudioUtil.PostWeaponNormalEvent(attachedWorld, OwnerRoleEntity.ID, eventName);
			_loopAudioInfo.Active = false;
		}
		bool flag = CameraUtil.IsCameraOwnerEntity(attachedWorld, OwnerRoleEntity.ID);
		string eventName2;
		if (flag)
		{
			eventName2 = (IsEmptyReload ? weaponPersistenceConfigData.EmptyReloadSound1P : weaponPersistenceConfigData.ReloadSound1P);
		}
		else
		{
			eventName2 = (IsEmptyReload ? weaponPersistenceConfigData.EmptyReloadSound3P : weaponPersistenceConfigData.ReloadSound3P);
		}
		AudioUtil.PostWeaponNormalEvent(attachedWorld, OwnerRoleEntity.ID, eventName2);
		_loopAudioInfo.Active = true;
		_loopAudioInfo.CameraOwner = flag;
		_loopAudioInfo.IsEmptyReload = IsEmptyReload;
	}

	private void OnVirtualAbilityInterrupt()
	{
		WeaponGotoStateType(EWeaponMainStateType.WS_Active);
	}

	public float GetDebugReloadTime()
	{
		return GetReloadStateTotalTime();
	}
}
