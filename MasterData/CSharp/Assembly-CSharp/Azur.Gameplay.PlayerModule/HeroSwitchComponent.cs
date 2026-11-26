using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.PlayerModule;

public class HeroSwitchComponent : MyPlayerComponent
{
	private bool m_PetHiddenAsMount;

	protected override void OnCreate()
	{
		base.OnCreate();
		m_PlayerData.formationSwitchCD = 0.0;
		m_PlayerUnit.AttachEvent(EPlayerInternalEvent.OnRefreshMainHeroPetActive, RefreshFormationMainPetActive);
		m_PlayerUnit.AttachEvent(EPlayerInternalEvent.SwitchHero, OnSwitchHero);
	}

	protected override void OnDispose()
	{
		m_PlayerUnit.RemoveEvent(EPlayerInternalEvent.OnRefreshMainHeroPetActive, RefreshFormationMainPetActive);
		m_PlayerUnit.RemoveEvent(EPlayerInternalEvent.SwitchHero, OnSwitchHero);
		base.OnDispose();
	}

	private void OnSwitchHero(long playerid, EPlayerInternalEvent prop, VarList vars = null)
	{
		if (CheckCanBattleSwitch())
		{
			bool freezeEnterSkill = vars?.GetBool(0) ?? false;
			bool freezeLeaveSkill = vars?.GetBool(1) ?? false;
			ESwitchSource source = (ESwitchSource)(vars?.GetInt(2) ?? 0);
			BattleSwitch(freezeEnterSkill, freezeLeaveSkill, source);
		}
	}

	private void BattleSwitch(bool freezeEnterSkill = false, bool freezeLeaveSkill = false, ESwitchSource source = ESwitchSource.Normal)
	{
		int entityId = EntityManager.ControllingHeroEntity.GetEntity<HeroEntity>().data.entityId;
		int switchTargetHeroEntityId = m_PlayerData.GetSwitchTargetHeroEntityId();
		foreach (KeyValuePair<int, FormationHero> formationHero in m_PlayerData.formationHeroes)
		{
			_ = formationHero.Key;
			FormationHero value = formationHero.Value;
			if (value.heroEntityId == switchTargetHeroEntityId)
			{
				value.heroSwitchStatus = EFormationHeroSwitchStatus.Present;
				value.petSwitchStatus = EFormationHeroSwitchStatus.Present;
			}
			else if (value.heroEntityId == entityId)
			{
				value.heroSwitchStatus = EFormationHeroSwitchStatus.Absent;
				value.petSwitchStatus = EFormationHeroSwitchStatus.Absent;
			}
		}
		m_PlayerData.formationSwitchCD = TimeUtility.Now + 1.0;
		SwitchHeroEventArgs e = ClassManager.Get<SwitchHeroEventArgs>();
		e.currentControlHeroId = entityId;
		e.switchHeroId = switchTargetHeroEntityId;
		e.freezeEnterSkill = freezeEnterSkill;
		e.freezeLeaveSkill = freezeLeaveSkill;
		e.switchSource = source;
		e.force = false;
		EL2CType type = EL2CType.SwitchHero;
		m_PlayerData.playerEntity.entity.DispatchEventL2C(type, e);
		ClassManager.Free(e);
		SetMainControl();
	}

	private void SetMainControl()
	{
		RefreshFormationMainPetActive(0L, EPlayerInternalEvent.OnRefreshMainHeroPetActive);
		switch (m_PlayerData.mainControlType)
		{
		case EPlayerMainControlType.Formation:
		{
			int switchTargetHeroEntityId = m_PlayerData.GetSwitchTargetHeroEntityId();
			m_PlayerData.mainControlEntityId = switchTargetHeroEntityId;
			DriveManager.DispatchDrive(EExternalDrive.CreateTeamEnd, null);
			break;
		}
		case EPlayerMainControlType.Mount:
		{
			int heroEntityId = m_PlayerData.GetFormationHero().heroEntityId;
			m_PlayerData.mountData.riderEntityId = heroEntityId;
			m_PlayerData.mainControlEntityId = m_PlayerData.mountData.mountEntityId;
			m_PlayerUnit.TriggerEvent(EPlayerInternalEvent.ChangeRideState, VarList.Get() < 3);
			break;
		}
		}
	}

	private bool CheckCanBattleSwitch()
	{
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity == null || !controllingHeroEntity.IsValid())
		{
			return false;
		}
		EntityHandle entity = EntityManager.GetEntity(m_PlayerData.GetSwitchTargetHeroEntityId());
		if (entity == null || !entity.IsValid())
		{
			return false;
		}
		return true;
	}

	private void RefreshFormationMainPetActive(long playerid = 0L, EPlayerInternalEvent prop = EPlayerInternalEvent.OnRefreshMainHeroPetActive, VarList vars = null)
	{
		PetEntity petEntity = m_PlayerData.GetPetEntity()?.GetEntity<PetEntity>();
		if (petEntity == null || petEntity.data.puzzleVisibilityOwned)
		{
			return;
		}
		ulong mountGuid = m_PlayerData.mountData.mountGuid;
		FormationHero formationHero = m_PlayerData.GetFormationHero();
		bool flag = m_PlayerData.mainControlType == EPlayerMainControlType.Mount;
		bool flag2 = MountUtil.IsServerMountGuid(mountGuid) && formationHero.createData.petGuid == mountGuid;
		bool flag3 = MountUtil.IsRidingMountOfType(EMountType.Vehicle);
		bool flag4 = !flag || (!flag2 && !flag3);
		if (flag & flag3)
		{
			DissolveOutPetOnVehicle(petEntity);
		}
		else if (flag4)
		{
			if (m_PetHiddenAsMount)
			{
				SetPetEntityVisible(visible: true);
			}
			else
			{
				PlayPetSwitchEnter(petEntity);
			}
		}
		else
		{
			SetPetEntityVisible(visible: false);
		}
	}

	private void DissolveOutPetOnVehicle(PetEntity pet)
	{
		if (!pet.data.controlProperty.show)
		{
			return;
		}
		using HeroSwitchBehaviorArgs heroSwitchBehaviorArgs = ClassManager.Get<HeroSwitchBehaviorArgs>();
		heroSwitchBehaviorArgs.behaviorType = EFluentBehaviorType.SwitchExit;
		heroSwitchBehaviorArgs.isNotMove = true;
		heroSwitchBehaviorArgs.direction = -pet.data.transform.forward;
		heroSwitchBehaviorArgs.vehicleSilentMode = EVehicleSilentMode.ForceNormal;
		heroSwitchBehaviorArgs.isSvrSync = false;
		pet.Transmit(ETransmitType.FluentBehavior, heroSwitchBehaviorArgs);
	}

	private void PlayPetSwitchEnter(PetEntity pet)
	{
		if (pet.data.controlProperty.show || pet.data.fluentBehaviorType == EFluentBehaviorType.SwitchEnter)
		{
			return;
		}
		HeroEntity heroEntity = pet.data.heroEntity?.GetEntity<HeroEntity>();
		if (heroEntity?.data == null)
		{
			return;
		}
		bool flag = heroEntity.state.GetCurrentStateType() == EFsmStateType.Ride;
		using HeroSwitchBehaviorArgs heroSwitchBehaviorArgs = ClassManager.Get<HeroSwitchBehaviorArgs>();
		heroSwitchBehaviorArgs.behaviorType = EFluentBehaviorType.SwitchEnter;
		heroSwitchBehaviorArgs.nextHero = pet.data.heroEntity;
		heroSwitchBehaviorArgs.position = (flag ? heroEntity.data.mountPetEntity.entity.data.transform.position : heroEntity.data.transform.position);
		heroSwitchBehaviorArgs.direction = (flag ? (heroEntity.data.mountPetEntity.entity.data.transform.rotation * BattleConfigManager.Data.heroSwitchDirection) : (heroEntity.data.transform.rotation * BattleConfigManager.Data.heroSwitchDirection));
		heroSwitchBehaviorArgs.isSwitcHerohEnter = true;
		heroSwitchBehaviorArgs.isSvrSync = false;
		pet.Transmit(ETransmitType.FluentBehavior, heroSwitchBehaviorArgs);
	}

	private void SetPetEntityVisible(bool visible)
	{
		m_PetHiddenAsMount = !visible;
		PlayerUnitHelper.SetPetEntityVisible(visible);
	}
}
